using EMR.BusinessManager.SplitPdf;
using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.FileStorage;
using EMR.FileStorage.Models;
using EMR.GetManager.GetDocumentBO.EmrDocument.V;
using EMR.GetManager.GetDocumentBO.EmrVersion.Ev;
using EMR.GetManager.Manager;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.MakeDocumentMerge
{
    class EmrDocumentMakeDocumentMergeBySdoCodeBehavior : BusinessBase, IExecute
    {
        private DocumentMergeSDO entity;
        private string resultData;
        private bool isRun = false;

        internal EmrDocumentMakeDocumentMergeBySdoCodeBehavior(DocumentMergeSDO data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentMakeDocumentMergeBySdoCodeBehavior(CommonParam param, DocumentMergeSDO data)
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
                    resultData = this.resultData;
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
                valid = valid && IsNotNull(this.entity);
                if (valid)
                {
                    Inventec.Common.Logging.LogSystem.Info("EmrDocumentMakeDocumentMergeBySdoCodeBehavior Run Begin");
                    EmrDocumentViewFilterQuery filter = new EmrDocumentViewFilterQuery();
                    filter.MERGE_CODE__EXACT = this.entity.MergeCode;
                    filter.DOCUMENT_NAME__EXACT = this.entity.DocumentName;
                    filter.IDs = this.entity.DocumentIds;
                    filter.IS_DELETE = false;
                    List<V_EMR_DOCUMENT> documents = new EmrDocumentGetManager(param).GetView<List<V_EMR_DOCUMENT>>(filter);
                    if (IsNotNullOrEmpty(documents))
                    {
                        if (ProcessMakeDocument(documents))
                        {
                            result = true;
                        }
                    }
                    else
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__VanBanDaBiXoa);
                    }
                    Inventec.Common.Logging.LogSystem.Info("EmrDocumentMakeDocumentMergeBySdoCodeBehavior Run End");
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

        private bool ProcessMakeDocument(List<V_EMR_DOCUMENT> documents)
        {
            bool result = false;
            try
            {
                if (IsNotNullOrEmpty(documents))
                {
                    double _oginalHeight = 0;
                    ImageOfPageDTO imageHeader = new ImageOfPageDTO();
                    //stream PDF for template info
                    MemoryStream splitHeaderStream = new MemoryStream();
                    documents = documents.OrderBy(o => o.DOCUMENT_TIME).ThenBy(o => o.CREATE_TIME).ToList();
                    V_EMR_DOCUMENT docLast = documents.Where(o => !String.IsNullOrWhiteSpace(o.LAST_VERSION_URL)).OrderByDescending(o => o.DOCUMENT_TIME).ThenByDescending(o => o.CREATE_TIME).FirstOrDefault();
                    if (IsNotNull(documents))
                    {
                        var outputHeaderStream = Inventec.Fss.Client.FileDownload.GetFile(docLast.LAST_VERSION_URL);
                        if (outputHeaderStream != null && outputHeaderStream.Length > 0)
                        {
                            MemoryStream splitFileHeaderStream = new MemoryStream();
                            MemoryStream splitFileContentStream = new MemoryStream();
                            outputHeaderStream.Position = 0;
                            ProcessFile.SplitPdfFileWithKey(outputHeaderStream, ref splitFileHeaderStream, ref splitFileContentStream, ref _oginalHeight, true, true);
                            if (splitFileHeaderStream.Length > 0)
                            {
                                splitFileHeaderStream.Position = 0;
                                splitFileHeaderStream.CopyTo(splitHeaderStream);
                                splitFileHeaderStream.Position = 0;
                                // Chi can trang dau tien: duyet lazy nen dung render ngay sau trang 1,
                                // khong render het roi bo nhu truoc.
                                var imgHeader = ProcessFile.GetFirstPageImage(splitFileHeaderStream);
                                if (imgHeader != null)
                                {
                                    imageHeader = imgHeader;
                                    Inventec.Common.Logging.LogSystem.Debug("GetFileDocumentMerge.1");
                                }
                            }
                            else if (splitFileContentStream.Length > 0)
                            {
                                splitFileContentStream.Position = 0;
                                splitFileContentStream.CopyTo(splitHeaderStream);
                            }

                            splitFileHeaderStream.Dispose();
                            splitFileContentStream.Dispose();
                        }
                    }

                    List<EmrDocContentModel> mongoContents = new List<EmrDocContentModel>();
                    List<EMR_DOCUMENT_CONTENT> contents = new List<EMR_DOCUMENT_CONTENT>();
                    if (WebConfig.STORAGE_OPTION == Constant.STORAGE_OPTION__MONGODB)
                    {
                        mongoContents = new EmrDocContentService().GetContentByDocumentIds(documents.Select(o => o.ID).ToList());
                    }

                    if (!IsNotNullOrEmpty(mongoContents))
                    {
                        var inResult = new EMR.DAO.Sql.SqlBuildResult();
                        DAOWorker.SqlDAO.BuildInClause(inResult, "DOCUMENT_ID", "DOC_ID", documents.Select(o => o.ID).ToList(), -1L);
                        string queryContent = "SELECT * FROM EMR_DOCUMENT_CONTENT WHERE IS_DELETE = 0 AND " + inResult.Conditions[0];
                        contents = DAOWorker.SqlDAO.GetSql<EMR_DOCUMENT_CONTENT>(queryContent, inResult.Parameters);
                    }

                    string outPdfFile = ProcessFile.GenerateTempFileWithin();

                    splitHeaderStream.Position = 0;
                    PdfReader reader = new PdfReader(splitHeaderStream);

                    iTextSharp.text.Rectangle pageSize = reader.GetPageSizeWithRotation(reader.NumberOfPages);

                    iTextSharp.text.Rectangle pageSize1 = ProcessFile.GetRectangleFromRectangle(pageSize, (float)_oginalHeight);

                    PdfReader tempReader = ProcessFile.GetTempReader(pageSize1);

                    using (FileStream fs = File.Open(outPdfFile, FileMode.Create, FileAccess.ReadWrite))
                    using (PdfStamper stam = new PdfStamper(tempReader, fs))
                    {
                        int pageIndex = 1;
                        float currentPageHeight = 0;

                        ProcessFile.AddImageToPdf(stam, imageHeader, ref pageIndex, ref currentPageHeight, (float)_oginalHeight, pageSize1);

                        foreach (var doc in documents)
                        {
                            try
                            {
                                //===== 1. MongoDB =====
                                if (mongoContents != null && mongoContents.Any(a => a.EmrDocumentId == doc.ID))
                                {
                                    var list = mongoContents
                                        .Where(o => o.EmrDocumentId == doc.ID)
                                        .OrderBy(o => o.CreatedAt);

                                    foreach (var item in list)
                                    {
                                        var dto = new ImageOfPageDTO
                                        {
                                            Height = (float)(item.ImageHeight ?? 0),
                                            Width = (float)(item.ImageWidth ?? 0),
                                            ImageContent = item.ImageContent
                                        };

                                        ProcessFile.AddImageToPdf(stam, dto, ref pageIndex, ref currentPageHeight, (float)_oginalHeight, pageSize1);

                                        dto = null;
                                    }
                                }
                                // ===== 2. Oracle contents =====
                                else if (contents != null && contents.Exists(o => o.DOCUMENT_ID == doc.ID))
                                {
                                    var list = contents
                                        .Where(o => o.DOCUMENT_ID == doc.ID)
                                        .OrderBy(o => o.ID);

                                    foreach (var item in list)
                                    {
                                        var dto = new ImageOfPageDTO
                                        {
                                            Height = (float)(item.IMAGE_HEIGHT ?? 0),
                                            Width = (float)(item.IMAGE_WIDTH ?? 0)
                                        };
                                        if (!String.IsNullOrWhiteSpace(item.URL))
                                        {
                                            using (MemoryStream outputStream = Inventec.Fss.Client.FileDownload.GetFile(item.URL))
                                            {
                                                if (outputStream == null || outputStream.Length == 0)
                                                    continue;

                                                outputStream.Position = 0;
                                                dto.ImageContent = outputStream.ToArray();
                                                var tempPath = Path.GetTempFileName();
                                                using (var fsc = File.Create(tempPath))
                                                {
                                                    outputStream.CopyTo(fsc);
                                                    dto.Path = tempPath;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            dto.ImageContent = item.IMAGE_CONTENT;
                                        }

                                        ProcessFile.AddImageToPdf(stam, dto, ref pageIndex, ref currentPageHeight, (float)_oginalHeight, pageSize1);

                                        dto = null;
                                    }
                                }
                                // ===== 3. File PDF gốc =====
                                else
                                {
                                    Inventec.Common.Logging.LogSystem.Info("3. File PDF gốc");
                                    using (MemoryStream outputStream = Inventec.Fss.Client.FileDownload.GetFile(doc.LAST_VERSION_URL))
                                    {
                                        if (outputStream == null || outputStream.Length == 0)
                                            continue;

                                        outputStream.Position = 0;

                                        MemoryStream header = new MemoryStream();
                                        MemoryStream content = new MemoryStream();

                                        ProcessFile.SplitPdfFileWithKey(outputStream, ref header, ref content, ref _oginalHeight, true, true);

                                        if (content.Length > 0)
                                        {
                                            // Render tung trang va day thang vao stamper, khong tich luy
                                            // toan bo anh cua tai lieu trong RAM (tranh don vao Large Object Heap).
                                            ProcessFile.AppendPdfPagesAsImages(content, stam, ref pageIndex, ref currentPageHeight, (float)_oginalHeight, pageSize1);
                                        }

                                        if (header != null) header.Dispose();
                                        if (content != null) content.Dispose();
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                // Ghi log lỗi cụ thể cho từng file nhưng không làm dừng chương trình
                                Inventec.Common.Logging.LogSystem.Error(string.Format("Lỗi xử lý file {0}: ", doc.LAST_VERSION_URL), ex);

                                // Tiếp tục vòng lặp để xử lý file tiếp theo
                                continue;
                            }
                        }
                    }

                    reader.Close();
                    splitHeaderStream.Dispose();

                    if (!String.IsNullOrWhiteSpace(outPdfFile))
                    {
                        byte[] pdfFile = File.ReadAllBytes(outPdfFile);
                        this.resultData = Convert.ToBase64String(pdfFile);
                        if (!String.IsNullOrWhiteSpace(this.resultData))
                        {
                            try
                            {
                                File.Delete(outPdfFile);
                            }
                            catch (Exception ex)
                            {
                                Inventec.Common.Logging.LogSystem.Error(ex);
                            }
                        }
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private void ProcessGetFromFss(List<EMR_DOCUMENT_CONTENT> contents)
        {
            try
            {
                if (IsNotNullOrEmpty(contents))
                {
                    List<EMR_DOCUMENT_CONTENT> getFiles = contents.Where(o => !String.IsNullOrWhiteSpace(o.URL)).ToList();
                    if (IsNotNullOrEmpty(getFiles))
                    {
                        List<Task> taskall = new List<Task>();
                        foreach (var item in getFiles)
                        {
                            Task ts = Task.Factory.StartNew((object obj) =>
                            {
                                EMR_DOCUMENT_CONTENT data = obj as EMR_DOCUMENT_CONTENT;
                                MemoryStream outputHeaderStream = Inventec.Fss.Client.FileDownload.GetFile(data.URL);
                                outputHeaderStream.Position = 0;
                                data.IMAGE_CONTENT = outputHeaderStream.ToArray();
                            }, item);
                            taskall.Add(ts);
                        }
                        Task.WaitAll(taskall.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private List<ImageOfPageDTO> ProcessImageData(V_EMR_DOCUMENT doc, List<EMR_VERSION> version, List<EMR_DOCUMENT_CONTENT> contents, int count)
        {
            List<ImageOfPageDTO> result = new List<ImageOfPageDTO>();
            try
            {
            }
            catch (Exception ex)
            {
                result = new List<ImageOfPageDTO>();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        void IExecute.Rollback()
        {
            this.RollbackData();
        }

        private void RollbackData()
        {
            try
            {
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
