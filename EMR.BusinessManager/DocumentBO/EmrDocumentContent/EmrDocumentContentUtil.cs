using EMR.BusinessManager.SplitPdf;
using EMR.ConfigManager;
using EMR.EFMODEL.DataModels;
using EMR.FileStorage;
using EMR.FileStorage.Models;
using EMR.GetManager.GetDocumentBO.EmrDocumentContent.Ev;
using EMR.UTILITY;
using Inventec.Core;
using Inventec.Fss.Utility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrDocumentContent
{
    class EmrDocumentContentUtil
    {
        internal static List<EMR_DOCUMENT_CONTENT> ProcessContentCreate(EMR_TREATMENT treatment, EMR_DOCUMENT document, MemoryStream resultStream)
        {
            List<EMR_DOCUMENT_CONTENT> result = null;
            try
            {
                if (!String.IsNullOrWhiteSpace(document.MERGE_CODE) && resultStream != null && resultStream.Length > 0)
                {
                    double height = 0;
                    double width = 0;
                    List<ImageOfPageADO> imageOfPageADOs = new List<ImageOfPageADO>();
                    resultStream.Position = 0;

                    ProcessFile.SplitPdfFileWithKey(resultStream, ref height, ref width, ref imageOfPageADOs);

                    if (imageOfPageADOs != null && imageOfPageADOs.Count > 0)
                    {
                        List<EmrDocContentModel> lstContent = new List<EmrDocContentModel>();
                        List<FileHolder> fileHolders = new List<FileHolder>();
                        foreach (var imageOfPage in imageOfPageADOs)
                        {
                            if (WebConfig.STORAGE_OPTION == Constant.STORAGE_OPTION__MONGODB)
                            {
                                EmrDocContentModel model = new EmrDocContentModel
                                {
                                    EmrDocumentId = document.ID,
                                    ImageContent = imageOfPage.ImageContent,
                                    ImageHeight = (decimal)imageOfPage.Height,
                                    ImageWidth = (decimal)imageOfPage.Width,
                                    Height = (decimal)height,
                                    Width = (decimal)width
                                };
                                lstContent.Add(model);
                            }
                            else
                            {
                                MemoryStream headerStream = ConvertUtil.Base64ToStream(ConvertUtil.ByteToBase64(imageOfPage.ImageContent));
                                headerStream.Position = 0;
                                FileHolder file = new FileHolder(headerStream, imageOfPage.PageNumber + ".jpg");
                                fileHolders.Add(file);
                            }
                        }

                        if (fileHolders != null && fileHolders.Count > 0)
                        {
                            result = new List<EMR_DOCUMENT_CONTENT>();
                            List<FileUploadInfo> upInfos = null;
                            try
                            {
                                string fileStoreLocation = Generator.DocumentSaveFolderGenerator.GetFolderName(treatment, document);
                                if (String.IsNullOrEmpty(fileStoreLocation)) fileStoreLocation = document.TREATMENT_CODE;
                                fileStoreLocation += "\\MergeDocument";
                                upInfos = Inventec.Fss.Client.FileUpload.UploadFile(Constant.APPLICATION_CODE, fileStoreLocation, fileHolders, false);
                            }
                            catch (Exception ex)
                            {
                                Inventec.Common.Logging.LogSystem.Error(ex);
                            }

                            if (upInfos != null && upInfos.Count > 0)
                            {
                                foreach (FileUploadInfo item in upInfos)
                                {
                                    ImageOfPageADO imageOfPage = imageOfPageADOs.FirstOrDefault(o => item.OriginalName.Contains(o.PageNumber.ToString()));

                                    EMR_DOCUMENT_CONTENT content = new EMR_DOCUMENT_CONTENT();
                                    content.DOCUMENT_ID = document.ID;
                                    content.HEIGHT = (decimal)height;
                                    content.WIDTH = (decimal)width;
                                    content.URL = item.Url;
                                    if (imageOfPage != null)
                                    {
                                        content.IMAGE_HEIGHT = (decimal)imageOfPage.Height;
                                        content.IMAGE_WIDTH = (decimal)imageOfPage.Width;
                                        content.NUM_ORDER = imageOfPage.PageNumber;
                                    }
                                    result.Add(content);
                                }
                            }
                        }

                        if (lstContent != null && lstContent.Count > 0)
                        {
                            string bucketName = document.CREATE_TIME.ToString().Substring(0, 6);
                            EmrDocContentService service = new EmrDocContentService();
                            try
                            {
                                service.DeleteByDocumentId(document.ID);
                            }
                            catch (Exception ex)
                            {
                                Inventec.Common.Logging.LogSystem.Error(ex);
                            }

                            if (!service.CreateContent(bucketName, lstContent))
                            {
                                Inventec.Common.Logging.LogSystem.Error("Tao EmrDocContent that bai (MongoDB)");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static void ProcessContentEdit(EMR_TREATMENT treatment, EMR_DOCUMENT document, MemoryStream resultStream, ref   List<EMR_DOCUMENT_CONTENT> contentCreate, ref List<EMR_DOCUMENT_CONTENT> contentDelete)
        {
            try
            {
                if (!String.IsNullOrWhiteSpace(document.MERGE_CODE) && resultStream != null && resultStream.Length > 0)
                {
                    contentCreate = ProcessContentCreate(treatment, document, resultStream);

                    EmrDocumentContentFilterQuery filter = new EmrDocumentContentFilterQuery();
                    filter.DOCUMENT_ID = document.ID;
                    contentDelete = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_DOCUMENT_CONTENT>>(filter);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
