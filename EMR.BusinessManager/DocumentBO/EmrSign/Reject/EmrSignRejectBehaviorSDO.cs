using AutoMapper;
using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.BusinessManager.Processor;
using EMR.BusinessManager.Sync.Integrate;
using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrDocumentType;
using EMR.CheckBusiness.EmrFlow;
using EMR.CheckBusiness.EmrSign;
using EMR.CheckBusiness.EmrSigner;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrSign.Reject
{
    class EmrSignRejectBehaviorSDO : BusinessBase, IExecute
    {
        private EmrSignRejectSDO entity;
        private EMR_SIGN recentSign;

        private IExecute emrSignUpdate;
        private IExecute emrDocumentCancel;

        private FireBaseNotificationProcessor notificationProcessor;

        internal EmrSignRejectBehaviorSDO(EmrSignRejectSDO data)
            : base()
        {
            this.entity = data;
            this.notificationProcessor = new FireBaseNotificationProcessor();
        }

        internal EmrSignRejectBehaviorSDO(CommonParam param, EmrSignRejectSDO data)
            : base(param)
        {
            this.entity = data;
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
                    resultData = this.recentSign;
                }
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

        private bool Run()
        {
            bool result = false;
            try
            {
                bool valid = true;
                EMR_SIGN raw = null;
                EMR_DOCUMENT document = null;
                EMR_SIGNER signer = null;
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();

                valid = valid && EmrSignCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrSignCheckVerifyId.Verify(param, this.entity.EmrSignId, ref raw);
                valid = valid && EmrSignCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyLoginname.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsNoReject.Verify(param, raw);
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, raw.DOCUMENT_ID, ref document);
                valid = valid && EmrSignCheckVerifyNumOrderSign.Verify(param, document, raw);
                valid = valid && EmrDocumentCheckVerifyIsNotDelete.Verify(param, document);
                valid = valid && EmrDocumentCheckVerifyIsNotFailed.Verify(param, document);
                //tài khoản chưa ký hoặc ký nhiều lần
                if (valid && raw.FLOW_ID.HasValue && (!String.IsNullOrWhiteSpace(raw.UN_SIGNERS) || !String.IsNullOrWhiteSpace(raw.LOGINNAME)))
                {
                    valid = valid && EmrFlowCheckVerifyIsAllowSign.Verify(param, raw, loginname, this.entity.RoomCode, this.entity.RoomTypeCode, ref signer);
                }
                else if (valid && raw.FLOW_ID.HasValue)
                {
                    V_EMR_SIGNER_FLOW signerFlow = null;
                    valid = valid && EmrFlowCheckVerifyIsAllowSign.Verify(param, raw.FLOW_ID.Value, loginname, this.entity.RoomCode, this.entity.RoomTypeCode, ref signerFlow);
                    valid = valid && EmrSignerCheckVerifyId.Verify(param, signerFlow.SIGNER_ID, ref signer);
                }
                EmrSignFilterQuery signFilter = new EmrSignFilterQuery();
                signFilter.DOCUMENT_ID = document.ID;
                List<EMR_SIGN> listSign = new GetDocumentBusiness().Get<List<EMR_SIGN>>(signFilter);
                valid = valid && EmrSignCheckVerifyDeleteDocument.Verify(param, listSign, document);

                if (valid)
                {
                    Mapper.CreateMap<EMR_SIGN, EMR_SIGN>();
                    EMR_SIGN before = Mapper.Map<EMR_SIGN>(raw);

                    this.ProcessSign(signer, raw, before);

                    this.UpdateDocument(document);

                    this.DocumentCancel(document);

                    result = true;

                    this.SendNotification(document, raw);
                    this.SendEmail(document);
                    this.SyncIntegrate(document);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                this.RollbackData();
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ProcessSign(EMR_SIGNER signer, EMR_SIGN raw, EMR_SIGN before)
        {
            if (signer != null)
            {
                raw.LOGINNAME = signer.LOGINNAME;
                raw.DEPARTMENT_CODE = signer.DEPARTMENT_CODE;
                raw.DEPARTMENT_NAME = signer.DEPARTMENT_NAME;
                raw.PCA_SERIAL = signer.PCA_SERIAL;
                raw.TITLE = signer.TITLE;
                raw.USERNAME = signer.USERNAME;
            }

            raw.REJECT_REASON = this.entity.RejectReason;
            raw.REJECT_TIME = Convert.ToInt64(DateTime.Now.ToString("yyyyMMddHHmmss"));

            this.emrSignUpdate = new DocumentBusinessObject(param).UpdateBehavior<EMR_SIGN>(raw, before);
            if (this.emrSignUpdate == null || !this.emrSignUpdate.Run())
            {
                throw new Exception("Update EMR_SIGN that bai");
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

        private void DocumentCancel(EMR_DOCUMENT document)
        {
            if (document != null)
            {
                CommonParam paramTreatment = new CommonParam();
                EmrDocumentCancelSDO sdo = new EmrDocumentCancelSDO();
                sdo.DocumentId = document.ID;
                sdo.CancelReason = this.entity.RejectReason;
                this.emrDocumentCancel = new DocumentBusinessObject(paramTreatment).CancelBehavior<EMR_DOCUMENT>(sdo);
                if (this.emrDocumentCancel == null || !this.emrDocumentCancel.Run())
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument_KhongHuyDuocVanBan, string.Join(",", paramTreatment.Messages));
                    throw new Exception("Huy van ban that bai" + LogUtil.TraceData("paramTreatment.Messages:", paramTreatment.GetMessage().ToList()));
                }
            }
        }

        private void SendNotification(EMR_DOCUMENT document, EMR_SIGN raw)
        {
            try
            {
                NotifyData d = new NotifyData();
                d.documentId = document.ID;
                d.RejectLoginname = raw.LOGINNAME;
                d.sendType = SendType.TU_CHOI_KY;
                this.notificationProcessor.Run(d);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SendEmail(EMR_DOCUMENT document)
        {
            try
            {
                new SendEmailNotiRejectProcessor().Run(document.ID);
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

        void IExecute.Rollback()
        {

        }

        private void RollbackData()
        {
            try
            {
                if (this.emrSignUpdate != null) this.emrSignUpdate.Rollback();
                if (this.emrDocumentCancel != null) this.emrDocumentCancel.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
