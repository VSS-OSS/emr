using AutoMapper;
using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.BusinessManager.Processor;
using EMR.BusinessManager.Sync.Integrate;
using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrSign;
using EMR.CheckBusiness.EmrTreatment;
using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.GetManager.GetDocumentBO.EmrVersion.Ev;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace EMR.BusinessManager.DocumentBO.EmrSign.PatientSign
{
    class EmrSignByPatientBehaviorSDO : BusinessBase, IExecute
    {
        private EmrSignHsmSDO entity;
        private EMR_SIGN recentSign;
        private EMR_VERSION recentVersion;

        private SendEmailToSignProcessor sendEmailProcessor;
        private FireBaseNotificationProcessor notificationProcessor;

        private IExecute emrSignUpdate;
        private IExecute emrSignCreate;
        private IExecute emrSignHistoryCreate;

        internal EmrSignByPatientBehaviorSDO(EmrSignHsmSDO data)
            : base()
        {
            this.Init(data);
        }

        internal EmrSignByPatientBehaviorSDO(CommonParam param, EmrSignHsmSDO data)
            : base(param)
        {
            this.Init(data);
        }

        private void Init(EmrSignHsmSDO data)
        {
            this.entity = data;
            this.sendEmailProcessor = new SendEmailToSignProcessor();
            this.notificationProcessor = new FireBaseNotificationProcessor();
        }

        bool IExecute.Run()
        {
            return this.Run();
        }

        bool IExecute.Run(ref object resultData)
        {
            bool result = false;
            try
            {
                if (this.Run())
                {
                    result = true;
                    EmrSignResultSDO rs = new EmrSignResultSDO();
                    rs.EmrSign = this.recentSign;
                    rs.EmrVersion = this.recentVersion;
                    resultData = rs;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                this.RollbackData();
                result = false;
            }
            return result;
        }

        private bool Run()
        {
            bool result = false;
            try
            {
                LogSystem.Info("Begin sign hsm");
                bool valid = true;
                EMR_DOCUMENT document = null;
                EMR_TREATMENT treatment = null;
                EMR_RELATION relation = null;
                EMR_SIGN raw = null;
                List<EMR_SIGN> listSign = null;
                EMR_SIGN oldSigned = null;

                Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => this.entity), this.entity));

                valid = valid && this.ValidData(this.entity);
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, this.entity.EmrDocumentId, ref document);
                valid = valid && EmrDocumentCheckVerifyOutSideTreatment.VerifyPatientSign(param, document);
                valid = valid && EmrDocumentCheckVerifyIsUnlock.Verify(param, document);
                valid = valid && EmrDocumentCheckVerifyIsNotFailed.Verify(param, document);
                valid = valid && EmrTreatmentCheckVerifyId.Verify(param, document.TREATMENT_ID.Value, ref treatment);
                valid = valid && EmrTreatmentCheckVerifyIsUnlock.Verify(param, treatment);
                valid = valid && EmrTreatmentCheckVerifyHasStoreWithKeyConfig.Verify(param, treatment, document.DOCUMENT_TYPE_ID);
                valid = valid && EmrTreatmentCheckVerifyApprovalSign.Verify(param, treatment);
                valid = valid && EmrTreatmentCheckVerifyApprovalStore.Verify(param, treatment);

                valid = valid && this.ValidData(document, ref oldSigned, ref this.recentVersion, ref listSign);

                if (this.entity.EmrSignId > 0)
                {
                    //đã thiết lập luồng ký
                    valid = valid && EmrSignCheckVerifyId.Verify(param, this.entity.EmrSignId, ref raw);
                    valid = valid && EmrSignCheckVerifyPatient.Verify(param, treatment, raw, entity, oldSigned, ref relation);
                }

                //chưa thiết lập hoặc không gửi lên vẫn kiểm tra xem có được ký hay không.
                valid = valid && this.ValidSign(this.entity, treatment, document, listSign, ref raw);
                valid = valid && EmrSignCheckVerifyLoginname.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsUnSigned.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsNoReject.Verify(param, raw);

                if (raw.ID > 0)
                {
                    valid = valid && EmrSignCheckVerifyNumOrderSign.Verify(param, document, raw, listSign);
                }

                //Kiểm tra bệnh nhân có được phép ký hay không
                valid = valid && EmrSignCheckVerifyPatientAllowSign.Verify(param, treatment, document);
                //Ký và ghi chú cho luồng bệnh nhân/người nhà: chỉ nhận ghi chú khi khóa EMR.EMR_SIGN.PATIENT_SIGN_DESCRIPTION_INFO.OPTION = 1
                if (valid && EmrSignCFG.IS_PATIENT_SIGN_DESCRIPTION_INFO)
                {
                    valid = valid && EmrSignCheckVerifyDescriptionLength.Verify(param, raw, this.entity.Description);
                }
                if (valid)
                {
                    this.ProcessSign(raw, document);
                    this.UpdateDocument(document);

                    result = true;

                    this.SendEmail(document);
                    this.SendNotification(document, raw);
                    this.SyncIntegrate(document);
                    this.DeleteVersion(this.recentVersion);
                }
                LogSystem.Info("End sign hsm");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.RollbackData();
                result = false;
            }
            return result;
        }

        /// <summary>
        /// đã thiết lập thì lấy thông tin cũ
        /// chưa thiết lập thì gán thông tin bệnh nhân
        /// </summary>
        /// <param name="emrSignHsmSDO"></param>
        /// <param name="listSign"></param>
        /// <param name="raw"></param>
        /// <returns></returns>
        private bool ValidSign(EmrSignHsmSDO entity, EMR_TREATMENT treatment, EMR_DOCUMENT document, List<EMR_SIGN> listSign, ref EMR_SIGN raw)
        {
            bool valid = true;
            try
            {
                if (!IsNotNull(raw) && IsNotNullOrEmpty(listSign))
                {
                    raw = PatientSignUtil.GetPatientSign(listSign, treatment.PATIENT_CODE);
                }

                if (!IsNotNull(raw))
                {
                    raw = new EMR_SIGN();
                    raw.IS_ACTIVE = Constant.IS_TRUE;
                    raw.PATIENT_CODE = treatment.PATIENT_CODE;
                    raw.NUM_ORDER = (IsNotNullOrEmpty(listSign) ? listSign.Max(o => o.NUM_ORDER) : 0) + 1;
                    raw.FIRST_NAME = treatment.FIRST_NAME;
                    raw.LAST_NAME = treatment.LAST_NAME;
                    raw.DOCUMENT_ID = document.ID;
                }

                if (raw.DOCUMENT_ID != entity.EmrDocumentId)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuDauVaoKhongHopLe);
                    throw new Exception("raw.DOCUMENT_ID != this.entity.DocumentId");
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, EMR.LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        private void ProcessSign(EMR_SIGN raw, EMR_DOCUMENT document)
        {
            Mapper.CreateMap<EMR_SIGN, EMR_SIGN>();
            EMR_SIGN before = Mapper.Map<EMR_SIGN>(raw);

            //Multi sign: keep the previous electronic signature as a history row before overwriting image/position
            this.emrSignHistoryCreate = PatientSignUtil.CreateHistorySign(param, before);

            raw.VERSION_ID = this.recentVersion.ID;
            raw.SIGN_TIME = Inventec.Common.DateTime.Get.Now();

            //Patient signature follows "multi sign" setting of the document type (same as staff)
            raw.IS_SIGNING = PatientSignUtil.GetIsSigning(document, this.entity.IsSigning, this.entity.IsFinishSign);

            raw.IS_SIGN_ELECTRONIC = Constant.IS_TRUE;
            raw.COOR_X_RECTANGLE = (decimal)this.entity.PointSign.CoorXRectangle;
            raw.COOR_Y_RECTANGLE = (decimal)this.entity.PointSign.CoorYRectangle;
            raw.MAX_PAGE_NUMBER = this.entity.PointSign.MaxPageNumber;
            raw.PAGE_NUMBER = this.entity.PointSign.PageNumber;
            raw.SIGN_IMAGE = this.entity.SignedImageData;

            if (this.entity.SignedImageData != null)
            {
                raw.IS_SIGN_BOARD = Constant.IS_TRUE;
            }

            if (String.IsNullOrWhiteSpace(raw.RELATION_NAME) && !String.IsNullOrWhiteSpace(this.entity.RelationName))
            {
                raw.RELATION_NAME = this.entity.RelationName;
            }

            if (String.IsNullOrWhiteSpace(raw.RELATION_PEOPLE_NAME) && !String.IsNullOrWhiteSpace(this.entity.RelationPeopleName))
            {
                raw.RELATION_PEOPLE_NAME = this.entity.RelationPeopleName;
            }

            //Khóa EMR.EMR_SIGN.PATIENT_SIGN_DESCRIPTION_INFO.OPTION khác 1 (mặc định): bỏ qua ghi chú gửi lên, giữ nguyên ghi chú cũ của dòng ký
            if (EmrSignCFG.IS_PATIENT_SIGN_DESCRIPTION_INFO && !String.IsNullOrWhiteSpace(this.entity.Description))
            {
                raw.DESCRIPTION = !String.IsNullOrWhiteSpace(raw.DESCRIPTION) ? string.Format("{0}<br>{1}", raw.DESCRIPTION, this.entity.Description) : this.entity.Description;
            }

            if (raw.ID > 0)
            {
                this.emrSignUpdate = new DocumentBusinessObject(param).UpdateBehavior<EMR_SIGN>(raw, before);
                if (this.emrSignUpdate == null || !this.emrSignUpdate.Run())
                {
                    throw new Exception("Update EMR_SIGN that bai");
                }
            }
            else
            {
                this.emrSignCreate = new DocumentBusinessObject(param).CreateBehavior<EMR_SIGN>(raw);
                if (this.emrSignCreate == null || !this.emrSignCreate.Run())
                {
                    throw new Exception("Create EMR_SIGN that bai");
                }
            }
            this.recentSign = raw;
        }

        private void UpdateDocument(EMR_DOCUMENT document)
        {
            if (document != null)
            {
                EmrDocumentUtil.UpdateTDL(document, null);
            }
        }

        private bool ValidData(EMR_DOCUMENT document, ref EMR_SIGN oldSigned, ref EMR_VERSION version, ref List<EMR_SIGN> listSign)
        {
            bool valid = true;
            try
            {
                EmrSignFilterQuery filter = new EmrSignFilterQuery();
                filter.DOCUMENT_ID = this.entity.EmrDocumentId;
                listSign = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(filter);
                if (IsNotNullOrEmpty(listSign) && listSign.Exists(e => e.VERSION_ID.HasValue) && document.IS_SIGN_PARALLEL != Constant.IS_TRUE)
                {
                    oldSigned = listSign.Where(o => o.VERSION_ID.HasValue).OrderByDescending(o => o.NUM_ORDER).FirstOrDefault();
                    // Lấy version mới nhất CHƯA bị xóa (IS_DELETE != 1) của văn bản, thay vì tin tưởng oldSigned.VERSION_ID.
                    // Khi luồng ký có từ 3 người trở lên, version mà người ký trước trỏ tới có thể đã bị
                    // DeleteOldVersionProcessor xóa file trên FSS -> tải file thất bại (FileDownloadException: Not Found).
                    EmrVersionFilterQuery verFilterSeq = new EmrVersionFilterQuery();
                    verFilterSeq.DOCUMENT_ID = this.entity.EmrDocumentId;
                    List<EMR_VERSION> listVersionSeq = new GetDocumentBusiness().Get<List<EMR_VERSION>>(verFilterSeq);
                    version = listVersionSeq != null ? listVersionSeq.Where(o => o.IS_DELETE != Constant.IS_TRUE).OrderByDescending(o => o.ID).FirstOrDefault() : null;
                }
                else
                {
                    EmrVersionFilterQuery verFilter = new EmrVersionFilterQuery();
                    verFilter.DOCUMENT_ID = this.entity.EmrDocumentId;
                    List<EMR_VERSION> listVersion = new GetDocumentBusiness().Get<List<EMR_VERSION>>(verFilter);
                    // Bỏ qua các version đã bị xóa (IS_DELETE = 1) vì file trên FSS đã bị xóa vật lý.
                    version = listVersion != null ? listVersion.Where(o => o.IS_DELETE != Constant.IS_TRUE).OrderByDescending(o => o.ID).FirstOrDefault() : null;
                }

                if (!IsNotNull(version))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new Exception("EMR_VERSION is null");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        private bool ValidData(EmrSignHsmSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsGreaterThanZero(data.EmrDocumentId)) throw new ArgumentNullException("data.EmrDocumentId");
                if (!IsNotNull(data.SignedImageData)) throw new ArgumentNullException("data.SignedImageData");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, EMR.LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        private void SendEmail(EMR_DOCUMENT document)
        {
            try
            {
                this.sendEmailProcessor.Run(document.ID);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SendNotification(EMR_DOCUMENT document, EMR_SIGN raw)
        {
            try
            {
                if (raw.IS_SIGNING != Constant.IS_TRUE)
                {
                    NotifyData d = new NotifyData();
                    d.documentId = document.ID;
                    d.SignedLoginname = raw.LOGINNAME;
                    if (document.IS_SIGN_PARALLEL == Constant.IS_TRUE)
                    {
                        d.sendType = SendType.KY_DUYET;
                    }
                    else
                    {
                        d.sendType = SendType.TRINH_KY_VA_KY_DUYET;
                    }
                    this.notificationProcessor.Run(d);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SyncIntegrate(EMR_DOCUMENT document)
        {
            try
            {
                new SyncIntegrateProcessor().InitThreadSync(document.ID);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void DeleteVersion(EMR_VERSION version)
        {
            try
            {
                List<EMR_VERSION> lst = new List<EMR_VERSION>() { version };
                new DeleteOldVersionProcessor().Run(lst);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        void IExecute.Rollback()
        {

        }

        private void RollbackData()
        {
            try
            {
                if (this.emrSignUpdate != null) this.emrSignUpdate.Rollback();
                if (this.emrSignCreate != null) this.emrSignCreate.Rollback();
                if (this.emrSignHistoryCreate != null) this.emrSignHistoryCreate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
