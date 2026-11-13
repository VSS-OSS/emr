using EMR.BusinessManager.Generator;
using EMR.CheckBusiness.EmrAttachment;
using EMR.CheckBusiness.EmrDocument;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetTreatmentBO;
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
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrAttachment.Create
{
    class EmrAttachmentCreateBehaviorSDO : BusinessBase, IExecute
    {
        private EmrAttachmentSDO data;
        private bool isRun = false;

        internal EmrAttachmentCreateBehaviorSDO(CommonParam param, EmrAttachmentSDO sdo)
            : base(param)
        {
            this.data = sdo;
        }

        private EMR_ATTACHMENT recentAttachment = null;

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
                    resultData = this.recentAttachment;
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
                EMR_DOCUMENT document = null;
                this.isRun = true;
                bool valid = true;
                valid = valid && EmrAttachmentCheckVerifyValidData.Verify(param, this.data);
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, data.DocumentId, ref document);
                valid = valid && EmrDocumentCheckVerifyIsUnlock.Verify(param, document);
                valid = valid && EmrDocumentCheckVerifyIsNotDelete.Verify(param, document);
                valid = valid && EmrDocumentCheckVerifyIsNotFailed.Verify(param, document);
                if (valid)
                {
                    EMR_ATTACHMENT attachment = this.MakeAttachment();
                    EMR_TREATMENT treatment = new GetTreatmentBusiness().Get<EMR_TREATMENT>(document.TREATMENT_ID);
                    this.SaveFileToFss(document, treatment, ref attachment);

                    if (!DAOWorker.EmrAttachmentDAO.Create(attachment))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrAttachment__TaoThatBai);
                        throw new Exception("Tao EMR_ATTACHMENT that bai");
                    }
                    this.recentAttachment = attachment;
                    result = true;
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

        EMR_ATTACHMENT MakeAttachment()
        {
            EMR_ATTACHMENT attachment = new EMR_ATTACHMENT();
            attachment.DOCUMENT_ID = data.DocumentId;
            attachment.ATTACHMENT_NAME = data.AttachmentName;
            attachment.EXTENSION = data.Extension;
            return attachment;
        }

        private void SaveFileToFss(EMR_DOCUMENT document, EMR_TREATMENT treatment, ref EMR_ATTACHMENT attachment)
        {
            MemoryStream originalStream = ConvertUtil.Base64ToStream(this.data.Base64Data);
            originalStream.Position = 0;
            FileUploadInfo upInfo = null;
            try
            {
                string fileName = "";
                if (!String.IsNullOrWhiteSpace(data.AttachmentName) && data.AttachmentName.EndsWith(data.Extension))
                {
                    fileName = data.AttachmentName;
                }
                else
                {
                    if (data.Extension.StartsWith("."))
                    {
                        fileName = "ATTACHMENT_FILE_" + Guid.NewGuid().ToString() + data.Extension;
                    }
                    else
                    {
                        fileName = "ATTACHMENT_FILE_" + Guid.NewGuid().ToString() + "." + data.Extension;
                    }
                }

                string fileStoreLocation = Generator.DocumentSaveFolderGenerator.GetFolderName(treatment, document);
                if (String.IsNullOrEmpty(fileStoreLocation)) fileStoreLocation = document.TREATMENT_CODE;
                upInfo = Inventec.Fss.Client.FileUpload.UploadFile(Constant.APPLICATION_CODE, fileStoreLocation, originalStream, fileName);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            if (upInfo == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__LuuFileThatBai);
                throw new Exception("Khong upload duoc file version len Fss");
            }

            attachment.URL = upInfo.Url;
        }

        void IExecute.Rollback()
        {

        }

        private void RollbackData()
        {
            try
            {
                if (IsNotNull(this.recentAttachment))
                {
                    if (!DAOWorker.EmrAttachmentDAO.Truncate(this.recentAttachment))
                    {
                        LogSystem.Warn("Rollback that bai. Kiem tra lai du lieu");
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
