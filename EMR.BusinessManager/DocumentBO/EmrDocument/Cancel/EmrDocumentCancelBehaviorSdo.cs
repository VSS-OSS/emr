using EMR.BusinessManager.EventLogUtil;
using EMR.BusinessManager.Generator;
using EMR.BusinessManager.Processor;
using EMR.BusinessManager.SplitPdf;
using EMR.BusinessManager.Sync.Integrate;
using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrDocumentType;
using EMR.CheckBusiness.EmrSign;
using EMR.CheckBusiness.EmrTreatment;
using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrDocumentType.Ev;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.GetManager.GetDocumentBO.EmrVersion.Ev;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Fss.Utility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Cancel
{
    class EmrDocumentCancelBehaviorSdo : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT> recentDocuments = new List<EMR_DOCUMENT>();
        private EmrDocumentCancelSDO entity;
        private bool isRun = false;
        private IExecute emrVersionCreate;
        private EMR_VERSION recentVersion;

        internal EmrDocumentCancelBehaviorSdo(EmrDocumentCancelSDO data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentCancelBehaviorSdo(CommonParam param, EmrDocumentCancelSDO data)
            : base(param)
        {
            this.entity = data;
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
                    resultData = this.entity;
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
                EMR_DOCUMENT raw = null;
                EMR_TREATMENT treatment = null;
                MemoryStream fileStream = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, this.entity.DocumentId, ref raw);
                valid = valid && EmrDocumentCheckVerifyIsUnlock.Verify(param, raw);
                if (raw.TREATMENT_ID.HasValue)
                {
                    valid = valid && EmrTreatmentCheckVerifyId.Verify(param, raw.TREATMENT_ID.Value, ref treatment);
                    valid = valid && EmrTreatmentCheckVerifyIsUnlock.Verify(param, treatment);
                    valid = valid && EmrTreatmentCheckVerifyHasStoreWithKeyConfig.Verify(param, treatment, raw.DOCUMENT_TYPE_ID);
                    valid = valid && EmrTreatmentCheckVerifyApprovalSign.Verify(param, treatment);
                    valid = valid && EmrTreatmentCheckVerifyApprovalStore.Verify(param, treatment);
                }

                EmrSignFilterQuery signFilter = new EmrSignFilterQuery();
                signFilter.DOCUMENT_ID = raw.ID;
                List<EMR_SIGN> listSign = new GetDocumentBusiness().Get<List<EMR_SIGN>>(signFilter);
                valid = valid && EmrSignCheckVerifyDeleteDocument.Verify(param, listSign, raw);
                valid = valid && this.ValidData(raw, ref fileStream);

                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_DOCUMENT, EMR_DOCUMENT>();
                    EMR_DOCUMENT before = AutoMapper.Mapper.Map<EMR_DOCUMENT>(raw);

                    if (!EmrDocumentCFG.DELETE_FILE__OPTION)
                    {
                        //thêm version có watermark văn bản đã hủy.
                        this.ProcessVersion(raw, treatment, fileStream);
                    }

                    raw.CANCEL_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    raw.CANCEL_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    raw.CANCEL_REASON = this.entity.CancelReason;

                    if (DAOWorker.EmrDocumentDAO.Update(raw))
                    {
                        if (!DAOWorker.EmrDocumentDAO.Delete(raw))
                        {
                            throw new Exception("Xoa EMR_DOCUMENT that bai");
                        }
                    }
                    else
                    {
                        throw new Exception("Xoa EMR_DOCUMENT that bai");
                    }

                    result = true;
                    this.recentDocuments.Add(before);
                    this.SyncIntegrate(raw);
                    this.DeleteVersion(raw, this.recentVersion);

                    //gửi lên cloud
                    new Sync.EmrCloud.DocumentDelete().Run(raw);

                    V_EMR_DOCUMENT data = new GetDocumentBusiness().GetView<V_EMR_DOCUMENT>(raw.ID);
                    //lưu nhật ký tác động
                    EmrDocumentDeleteLog.Run(data, LibraryEventLog.EventLog.Enum.EmrDocumentEventLogDelete);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool ValidData(EMR_DOCUMENT raw, ref MemoryStream oldVerStream)
        {
            bool valid = true;
            try
            {
                EmrVersionFilterQuery verFilter = new EmrVersionFilterQuery();
                verFilter.DOCUMENT_ID = raw.ID;
                List<EMR_VERSION> listVersion = new GetDocumentBusiness().Get<List<EMR_VERSION>>(verFilter);
                EMR_VERSION version = listVersion != null ? listVersion.OrderByDescending(o => o.ID).FirstOrDefault() : null;
                if (version == null || String.IsNullOrWhiteSpace(version.URL))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new Exception("EMR_VERSION is null or EMR_VERSION khong co URL");
                }
                if (!String.IsNullOrEmpty(raw.CANCELER))
                {
                    var canceler = raw.CANCELER;
                    if (!String.IsNullOrWhiteSpace(version.URL) && version.URL.Contains(canceler + "."))
                    {
                        version.URL = version.URL.Remove(version.URL.LastIndexOf(canceler + "."), canceler.Length);
                    }
                }
                MemoryStream stream = Inventec.Fss.Client.FileDownload.GetFile(version.URL);
                if (stream == null || stream.Length <= 0)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new Exception("EMR_VERSION.URL invalid");
                }
                stream.Position = 0;
                oldVerStream = stream;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        private void ProcessVersion(EMR_DOCUMENT document, EMR_TREATMENT treatment, MemoryStream fileStream)
        {
            FileUploadInfo upInfo = null;
            try
            {
                fileStream.Position = 0;
                MemoryStream stream = new MemoryStream();
                ProcessFile.AddWatermark(fileStream, ref stream, MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrDocument__VanBanBiHuy));

                string fileStoreLocation = DocumentSaveFolderGenerator.GetFolderName(treatment, document);
                if (String.IsNullOrEmpty(fileStoreLocation)) fileStoreLocation = document.TREATMENT_CODE;

                upInfo = Inventec.Fss.Client.FileUpload.UploadFile(Constant.APPLICATION_CODE, fileStoreLocation, stream, string.Format("Mã hồ sơ({0})", document.TREATMENT_CODE) + ".pdf", false);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            if (!IsNotNull(upInfo))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__LuuFileThatBai);
                throw new Exception("Khong upload duoc file version len Fss");
            }

            EMR_VERSION version = new EMR_VERSION();
            version.DOCUMENT_ID = document.ID;
            version.URL = upInfo.Url;

            this.emrVersionCreate = new DocumentBusinessObject(param).CreateBehavior<EMR_VERSION>(version);
            if (this.emrVersionCreate == null || !this.emrVersionCreate.Run())
            {
                throw new Exception("Tao EMR_VERSION that bai");
            }

            this.recentVersion = version;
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

        private void DeleteVersion(EMR_DOCUMENT document, EMR_VERSION version)
        {
            try
            {
                var delete = new DeleteOldVersionProcessor();
                if (EmrDocumentCFG.DELETE_FILE__OPTION)
                {
                    List<EMR_DOCUMENT> lst = new List<EMR_DOCUMENT>() { document };
                    delete.Run(lst);
                }
                else
                {
                    List<EMR_VERSION> lst = new List<EMR_VERSION>() { version };
                    delete.Run(lst);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        void IExecute.Rollback()
        {
            this.RollbackData();
        }

        private void RollbackData()
        {
            try
            {
                if (IsNotNullOrEmpty(this.recentDocuments))
                {
                    if (!DAOWorker.EmrDocumentDAO.UpdateList(this.recentDocuments))
                    {
                        LogSystem.Warn("Rollback that bai. Kiem tra lai du lieu");
                    }
                }

                if (this.emrVersionCreate != null) this.emrVersionCreate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
