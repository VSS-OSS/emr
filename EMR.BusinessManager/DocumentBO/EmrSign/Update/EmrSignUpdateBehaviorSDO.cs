using AutoMapper;
using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.BusinessManager.EventLogUtil;
using EMR.BusinessManager.Processor;
using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrSign;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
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

namespace EMR.BusinessManager.DocumentBO.EmrSign.Update
{
    class EmrSignUpdateBehaviorSDO : BusinessBase, IExecute
    {
        private List<EMR_SIGN> recentSigns = new List<EMR_SIGN>();
        private EmrSignUpdateSDO data;
        private bool isRun = false;

        private IExecute emrSignCreate;
        private IExecute emrSignUpdate;
        private SendEmailToSignProcessor sendEmailProcessor;
        private FireBaseNotificationProcessor notificationProcessor;

        internal EmrSignUpdateBehaviorSDO(EmrSignUpdateSDO inData)
            : base()
        {
            this.Init(inData);
        }

        internal EmrSignUpdateBehaviorSDO(CommonParam param, EmrSignUpdateSDO inData)
            : base(param)
        {
            this.Init(inData);
        }

        private void Init(EmrSignUpdateSDO inData)
        {
            this.data = inData;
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
                    resultData = this.recentSigns;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                resultData = null;
            }
            return result;
        }

        private bool Run()
        {
            bool result = false;
            try
            {
                if (this.isRun)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__NghiepVuDaDuocXuLy);
                    LogSystem.Error("Nghiep vu da duoc xu ly, khong cho phep xu ly lai");
                    return false;
                }
                this.isRun = true;
                bool valid = true;
                EMR_DOCUMENT document = null;
                List<EMR_SIGN> listOld = null;
                valid = valid && IsNotNull(this.data);
                valid = valid && (IsNotNullOrEmpty(this.data.Creates) || IsNotNullOrEmpty(this.data.Updates));
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, this.data.DocumentId, ref document);
                valid = valid && EmrDocumentCheckVerifyIsUnlock.Verify(param, document);
                valid = valid && EmrDocumentCheckVerifyIsNotDelete.Verify(param, document);
                valid = valid && EmrDocumentCheckVerifyIsNotFailed.Verify(param, document);
                valid = valid && (!IsNotNullOrEmpty(this.data.Creates) || EmrSignCheckVerifyValidData.Verify(param, this.data.Creates));
                valid = valid && (!IsNotNullOrEmpty(this.data.Updates) || EmrSignCheckVerifyValidData.Verify(param, this.data.Updates));
                if (valid)
                {
                    listOld = this.GetOldSign();
                    List<EMR_SIGN> oldUpdates = new List<EMR_SIGN>();
                    List<EMR_SIGN> listNew = new List<EMR_SIGN>();
                    EMR_SIGN hasReject = listOld != null ? listOld.FirstOrDefault(o => o.REJECT_TIME.HasValue) : null;
                    if (hasReject != null)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__VanBanDaBiTuChoiKy, this.GetNameReject(hasReject));
                        return false;
                    }
                    EMR_SIGN newSigned = listOld != null ? listOld.LastOrDefault(o => o.VERSION_ID.HasValue || o.SIGN_TIME.HasValue) : null;
                    EMR_SIGN nextOld = listOld != null ? listOld.FirstOrDefault(o => !o.VERSION_ID.HasValue || (o.IS_SIGNING.HasValue && o.IS_SIGNING.Value == Constant.IS_TRUE)) : null;

                    Mapper.CreateMap<EMR_SIGN, EMR_SIGN>();
                    if (IsNotNullOrEmpty(this.data.Updates))
                    {
                        foreach (EMR_SIGN up in this.data.Updates)
                        {
                            EMR_SIGN old = listOld != null ? listOld.FirstOrDefault(o => o.ID == up.ID) : null;
                            if (old == null)
                            {
                                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuDauVaoKhongHopLe);
                                throw new Exception("Id update invalid: \n" + LogUtil.TraceData("Update", up));
                            }
                            //if (old.SIGN_TIME.HasValue || old.VERSION_ID.HasValue)
                            if (!EmrSignCheckVerifyIsUnSigned.Verify(param, up))
                            {
                                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuDauVaoKhongHopLe);
                                throw new Exception("Id update invalid. Nguoi ky da ky: \n" + LogUtil.TraceData("Update", up));
                            }
                            if (document.IS_SIGN_PARALLEL != Constant.IS_TRUE && newSigned != null && old.NUM_ORDER <= newSigned.NUM_ORDER)
                            {
                                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__ThuTuKyKhongNhoHonNguoiDaKy);
                                throw new Exception("NumOrder khong duoc nho hon NumOrder cua nguoi ky gan nhat: \n" + LogUtil.TraceData("Update", up));
                            }
                            up.DOCUMENT_ID = this.data.DocumentId;
                            oldUpdates.Add(old);
                        }
                        listNew.AddRange(this.data.Updates);
                    }

                    if (IsNotNullOrEmpty(this.data.Creates))
                    {
                        this.data.Creates.ForEach(o => o.DOCUMENT_ID = this.data.DocumentId);
                        if (newSigned != null && this.data.Creates.Any(a => a.NUM_ORDER <= newSigned.NUM_ORDER))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__ThuTuKyKhongNhoHonNguoiDaKy);
                            throw new Exception("NumOrder khong duoc nho hon NumOrder cua nguoi ky gan nhat: \n" + LogUtil.TraceData("Creates", this.data.Creates));
                        }
                        listNew.AddRange(this.data.Creates);
                    }

                    if (IsNotNullOrEmpty(listOld))
                    {
                        listNew.AddRange(listOld.Where(o => this.data.Updates == null || !this.data.Updates.Any(a => a.ID == o.ID)).ToList());
                    }

                    if (!EmrSignCheckVerifyDuplicate.Verify(param, listNew))
                    {
                        return false;
                    }

                    if (IsNotNullOrEmpty(this.data.Updates))
                    {
                        this.emrSignUpdate = new DocumentBusinessObject(param).UpdateBehavior<EMR_SIGN>(this.data.Updates, oldUpdates);
                        if (this.emrSignUpdate == null || !this.emrSignUpdate.Run())
                        {
                            throw new Exception("Sua EMR_SIGN that bai");
                        }
                    }
                    if (IsNotNullOrEmpty(this.data.Creates))
                    {
                        this.emrSignCreate = new DocumentBusinessObject(param).CreateBehavior<EMR_SIGN>(this.data.Creates);
                        if (this.emrSignCreate == null || !this.emrSignCreate.Run())
                        {
                            throw new Exception("Tao EMR_SIGN that bai");
                        }
                    }

                    this.UpdateDocument(document, listNew);

                    result = true;
                    this.recentSigns = listNew;
                    EMR_SIGN nextNew = listNew.OrderBy(o => o.NUM_ORDER).FirstOrDefault(o => !o.VERSION_ID.HasValue || (o.IS_SIGNING.HasValue && o.IS_SIGNING.Value == Constant.IS_TRUE));
                    this.SendEmail(document, nextOld, nextNew);
                    this.SendNotification(document, nextOld, nextNew);
                    new Sync.Integrate.PatientSignNotifyProcessor().InitThread(document.ID);

                    EmrSignLog.Edit(document, listOld, listNew, LibraryEventLog.EventLog.Enum.EmrSignEventLogUpdate);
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

        private void UpdateDocument(EMR_DOCUMENT document, List<EMR_SIGN> signs)
        {
            if (document != null)
            {
                EmrDocumentUtil.UpdateTDL(document, signs);
            }
        }

        private void SendEmail(EMR_DOCUMENT document, EMR_SIGN nextOld, EMR_SIGN nextNew)
        {
            try
            {
                if (document.IS_SIGN_PARALLEL == Constant.IS_TRUE || (nextNew != null && (nextOld == null || nextNew.LOGINNAME != nextOld.LOGINNAME)))
                {
                    this.sendEmailProcessor.Run(this.data.DocumentId);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SendNotification(EMR_DOCUMENT document, EMR_SIGN nextOld, EMR_SIGN nextNew)
        {
            try
            {
                if (document.IS_SIGN_PARALLEL == Constant.IS_TRUE || (nextNew != null && (nextOld == null || nextNew.LOGINNAME != nextOld.LOGINNAME)))
                {
                    NotifyData d = new NotifyData();
                    d.documentId = document.ID;
                    d.NextLoginname = nextNew != null ? nextNew.LOGINNAME : null;
                    d.sendType = SendType.TRINH_KY;
                    this.notificationProcessor.Run(d);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private string GetNameReject(EMR_SIGN reject)
        {
            string result = "";
            try
            {
                if (!String.IsNullOrWhiteSpace(reject.LOGINNAME))
                {
                    result = String.Format("{0} - {1}", reject.LOGINNAME, reject.USERNAME);
                }
                else if (!String.IsNullOrWhiteSpace(reject.PATIENT_CODE))
                {
                    result = String.Format("{0} - {1}", reject.PATIENT_CODE, reject.VIR_PATIENT_NAME);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private List<EMR_SIGN> GetOldSign()
        {
            List<EMR_SIGN> olds = null;

            EmrSignFilterQuery sFilter = new EmrSignFilterQuery();
            sFilter.ORDER_DIRECTION = "ASC";
            sFilter.ORDER_FIELD = "NUM_ORDER";
            sFilter.DOCUMENT_ID = this.data.DocumentId;
            olds = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(sFilter);
            return olds;
        }

        void IExecute.Rollback()
        {
            //this.RollbackData();
        }

        private void RollbackData()
        {
            try
            {
                if (this.emrSignCreate != null) this.emrSignCreate.Rollback();
                if (this.emrSignUpdate != null) this.emrSignUpdate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
