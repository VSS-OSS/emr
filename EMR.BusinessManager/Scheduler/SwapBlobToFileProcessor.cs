using AutoMapper;
using EMR.BusinessManager.DocumentBO;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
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

namespace EMR.BusinessManager.Scheduler
{
    public class SwapBlobToFileProcessor : BusinessBase
    {
        private static bool IS_RUNNING = false;

        public SwapBlobToFileProcessor()
            : base()
        {

        }

        public SwapBlobToFileProcessor(CommonParam param)
            : base(param)
        {

        }

        public void Run()
        {
            try
            {
                if (IS_RUNNING)
                {
                    LogSystem.Info("Tien trinh SwapBlobToFileProcessor dang duoc chay. Khong cho phep khoi tao tien trinh moi");
                    return;
                }

                IS_RUNNING = true;

                string sql = "SELECT * FROM EMR_DOCUMENT_CONTENT WHERE URL IS NULL FETCH FIRST 100 ROWS ONLY";

                List<EMR_DOCUMENT_CONTENT> documentContents = DAOWorker.SqlDAO.GetSql<EMR_DOCUMENT_CONTENT>(sql);
                if (IsNotNullOrEmpty(documentContents))
                {
                    List<EMR_TREATMENT> treatments = null;
                    List<EMR_DOCUMENT> documents = null;

                    List<long> documentIds = documentContents.Select(s => s.DOCUMENT_ID).Distinct().ToList();
                    var docInResult = new EMR.DAO.Sql.SqlBuildResult();
                    DAOWorker.SqlDAO.BuildInClause(docInResult, "ID", "DOC_ID", documentIds, -1L);
                    string docs = "SELECT * FROM EMR_DOCUMENT WHERE " + docInResult.Conditions[0];

                    documents = DAOWorker.SqlDAO.GetSql<EMR_DOCUMENT>(docs, docInResult.Parameters);
                    if (IsNotNullOrEmpty(documents) && documents.Any(o => o.TREATMENT_ID.HasValue))
                    {
                        List<long> treatmentIds = documents.Where(o => o.TREATMENT_ID.HasValue).Select(s => s.TREATMENT_ID.Value).Distinct().ToList();
                        var treaInResult = new EMR.DAO.Sql.SqlBuildResult();
                        DAOWorker.SqlDAO.BuildInClause(treaInResult, "ID", "TREA_ID", treatmentIds, -1L);
                        string treas = "SELECT * FROM EMR_TREATMENT WHERE " + treaInResult.Conditions[0];
                        treatments = DAOWorker.SqlDAO.GetSql<EMR_TREATMENT>(treas, treaInResult.Parameters);
                    }

                    foreach (var item in documentContents)
                    {
                        EMR_DOCUMENT document = documents != null && documents.Count > 0 ? documents.FirstOrDefault(o => o.ID == item.DOCUMENT_ID) : null;
                        EMR_TREATMENT treatment = treatments != null && treatments.Count > 0 && document != null ? treatments.FirstOrDefault(o => o.ID == document.TREATMENT_ID) : null;

                        EMR_DOCUMENT_CONTENT contentNew = null;
                        if (document != null && treatment != null)
                        {
                            MemoryStream headerStream = ConvertUtil.Base64ToStream(ConvertUtil.ByteToBase64(item.IMAGE_CONTENT));
                            headerStream.Position = 0;
                            FileUploadInfo upInfo = null;
                            try
                            {
                                string fileName = String.Format("{0}_{1}.jpg", document.DOCUMENT_CODE, item.NUM_ORDER);

                                string fileStoreLocation = Generator.DocumentSaveFolderGenerator.GetFolderName(treatment, document);
                                if (String.IsNullOrEmpty(fileStoreLocation)) fileStoreLocation = document.TREATMENT_CODE;
                                fileStoreLocation += "\\MergeDocument";
                                upInfo = Inventec.Fss.Client.FileUpload.UploadFile(Constant.APPLICATION_CODE, fileStoreLocation, headerStream, fileName, false);
                            }
                            catch (Exception ex)
                            {
                                Inventec.Common.Logging.LogSystem.Error(ex);
                            }
                            if (upInfo != null)
                            {
                                Mapper.CreateMap<EMR_DOCUMENT_CONTENT, EMR_DOCUMENT_CONTENT>();
                                contentNew = Mapper.Map<EMR_DOCUMENT_CONTENT>(item);
                                contentNew.IMAGE_CONTENT = null;
                                contentNew.URL = upInfo.Url;
                            }
                        }

                        if (IsNotNull(contentNew) && !String.IsNullOrWhiteSpace(contentNew.URL))
                        {
                            var emrContentCreate = new DocumentBusinessObject(param).CreateBehavior<EMR_DOCUMENT_CONTENT>(contentNew);
                            if (emrContentCreate == null || !emrContentCreate.Run())
                            {
                                Inventec.Common.Logging.LogSystem.Error("Tao EMR_DOCUMENT_CONTENT that bai");
                            }
                        }

                        //luon xoa EMR_DOCUMENT_CONTENT khong thuoc van ban nao ca
                        //xoa sau khi tao file thay the
                        if (!IsNotNull(document) || IsNotNull(contentNew))
                        {
                            var emrContentDelete = new DocumentBusinessObject(param).TruncateBehavior<EMR_DOCUMENT_CONTENT>(item, item);
                            if (emrContentDelete == null || !emrContentDelete.Run())
                            {
                                Inventec.Common.Logging.LogSystem.Error("Xoa EMR_DOCUMENT_CONTENT that bai");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            IS_RUNNING = false;
        }
    }
}
