using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrDocument;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.CheckBusiness.EmrTreatment;
using EMR.BusinessManager.Sync.Integrate;
using System.IO;
using Inventec.Fss.Utility;
using EMR.BusinessManager.SplitPdf;
using EMR.GetManager.GetDocumentBO;
using EMR.BusinessManager.EventLogUtil;
using EMR.BusinessManager.Processor;
using EMR.ConfigManager;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Delete
{
    class EmrDocumentDeleteBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT> recentDocuments = new List<EMR_DOCUMENT>();
        private List<EMR_DOCUMENT> entity;
        private bool isRun = false;
        private IExecute emrVersionCreate;

        internal EmrDocumentDeleteBehaviorListEv(List<EMR_DOCUMENT> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentDeleteBehaviorListEv(CommonParam param, List<EMR_DOCUMENT> data)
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
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                List<EMR_DOCUMENT> listRaw = null;
                List<EMR_TREATMENT> listTreatment = null;
                Dictionary<long, MemoryStream> dicFile = new Dictionary<long, MemoryStream>();
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                valid = valid && EmrDocumentCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrDocumentCheckVerifyMustCancelBeforeDelete.Verify(param, listRaw, loginname);
                if (listRaw.Any(o => o.TREATMENT_ID.HasValue))
                {
                    List<long> treatmentIds = listRaw.Where(o => o.TREATMENT_ID.HasValue).Select(s => s.TREATMENT_ID.Value).Distinct().ToList();
                    valid = valid && EmrTreatmentCheckVerifyId.Verify(param, treatmentIds, ref listTreatment);
                    valid = valid && EmrTreatmentCheckVerifyIsUnlock.Verify(param, listTreatment);
                    valid = valid && EmrTreatmentCheckVerifyHasNoStoreTime.Verify(param, listTreatment);
                }

                foreach (var raw in listRaw)
                {
                    MemoryStream fileStream = null;
                    valid = valid && EmrDocumentCheckVerifyIsCreator.Verify(param, raw);
                    valid = valid && EmrDocumentCheckVerifyIsNotDelete.Verify(param, raw);
                    valid = valid && this.ValidData(raw, ref fileStream);
                    if (IsNotNull(fileStream))
                    {
                        dicFile[raw.ID] = fileStream;
                    }
                }

                if (valid)
                {
                    List<EMR_VERSION> listVersion = new List<EMR_VERSION>();
                    AutoMapper.Mapper.CreateMap<EMR_DOCUMENT, EMR_DOCUMENT>();
                    List<EMR_DOCUMENT> befores = AutoMapper.Mapper.Map<List<EMR_DOCUMENT>>(listRaw);
                    foreach (var raw in listRaw)
                    {
                        if (dicFile.ContainsKey(raw.ID))
                        {
                            EMR_TREATMENT treatment = listTreatment.Where(o => o.ID == raw.TREATMENT_ID).FirstOrDefault();
                            //thêm version có watermark văn bản đã hủy.
                            EMR_VERSION version = this.ProcessVersion(raw, treatment, dicFile[raw.ID]);
                            if (IsNotNull(version))
                            {
                                listVersion.Add(version);
                            }
                        }

                        raw.CANCEL_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                        raw.CANCEL_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    }

                    this.emrVersionCreate = new DocumentBusinessObject(param).CreateBehavior<List<EMR_VERSION>>(listVersion);
                    if (this.emrVersionCreate == null || !this.emrVersionCreate.Run())
                    {
                        throw new Exception("Tao EMR_VERSION that bai");
                    }

                    if (DAOWorker.EmrDocumentDAO.UpdateList(listRaw))
                    {
                        if (!DAOWorker.EmrDocumentDAO.DeleteList(listRaw))
                        {
                            throw new Exception("Xoa EMR_DOCUMENT that bai");
                        }
                    }
                    else
                    {
                        throw new Exception("Xoa EMR_DOCUMENT that bai");
                    }

                    result = true;
                    this.recentDocuments.AddRange(befores);
                    this.SyncIntegrate(listRaw);
                    this.DeleteVersion(listRaw, listVersion);

                    List<V_EMR_DOCUMENT> datas = new GetDocumentBusiness().GetView<List<V_EMR_DOCUMENT>>(listRaw.Select(s => s.ID).ToList());
                    //lưu nhật ký tác động
                    foreach (var data in datas)
                    {
                        EmrDocumentDeleteLog.Run(data, LibraryEventLog.EventLog.Enum.EmrDocumentEventLogDelete);
                    }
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

        private void DeleteVersion(List<EMR_DOCUMENT> datas, List<EMR_VERSION> listVersion)
        {
            try
            {
                var delete = new DeleteOldVersionProcessor();
                if (EmrDocumentCFG.DELETE_FILE__OPTION)
                {
                    delete.Run(datas);
                }
                else
                {
                    delete.Run(listVersion);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private EMR_VERSION ProcessVersion(EMR_DOCUMENT document, EMR_TREATMENT treatment, MemoryStream fileStream)
        {
            FileUploadInfo upInfo = null;
            try
            {
                fileStream.Position = 0;
                MemoryStream stream = new MemoryStream();
                ProcessFile.AddWatermark(fileStream, ref stream, MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrDocument__VanBanBiHuy));

                string fileStoreLocation = Generator.DocumentSaveFolderGenerator.GetFolderName(treatment, document);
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

            return version;
        }

        private bool ValidData(EMR_DOCUMENT raw, ref MemoryStream oldVerStream)
        {
            bool valid = true;
            try
            {
                if (raw == null || String.IsNullOrWhiteSpace(raw.LAST_VERSION_URL))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new Exception("EMR_VERSION is null or EMR_VERSION khong co URL");
                }
                MemoryStream stream = Inventec.Fss.Client.FileDownload.GetFile(raw.LAST_VERSION_URL);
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

        private void SyncIntegrate(List<EMR_DOCUMENT> documents)
        {
            try
            {
                foreach (var document in documents)
                {
                    new SyncIntegrateProcessor().InitThreadSync(document.ID);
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

                if (this.emrVersionCreate != null)
                {
                    this.emrVersionCreate.Rollback();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
