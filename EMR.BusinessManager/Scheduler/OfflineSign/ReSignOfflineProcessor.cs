using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrOfflineSign.Ev;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Common.SignFile;
using Inventec.Core;
using Inventec.Sign.Bkavca;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.Scheduler.OfflineSign
{
    enum ResultType
    {

    }

    class Document
    {
        public long ID { get; set; }
        public string TREATMENT_CODE { get; set; }
        public string MERGE_CODE { get; set; }
        public string DOCUMENT_FILE_TYPE { get; set; }
    }

    public class ReSignOfflineProcessor : BusinessBase
    {
        private static bool IS_RUNNING = false;

        public ReSignOfflineProcessor()
            : base()
        {

        }

        public ReSignOfflineProcessor(CommonParam param)
            : base(param)
        {

        }

        public void Run()
        {
            try
            {
                if (IS_RUNNING)
                {
                    LogSystem.Info("Tien trinh ReSignOfflineProcessor dang duoc chay. Khong cho phep khoi tao tien trinh moi");
                    return;
                }

                IS_RUNNING = true;
                long? currentTime = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
                long? offlineSignDateBefore = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Today.AddDays(-(CommonCFG.OFFLINE_SIGN__DAY_NUMBER)));

                string sql = new StringBuilder()
                .Append("SELECT ID, TREATMENT_CODE, MERGE_CODE, DOCUMENT_FILE_TYPE FROM EMR_DOCUMENT WHERE IS_DELETE = 0 AND REJECTER IS NULL ")
                .Append("AND COUNT_RESIGN_WAIT > 0 ")
                .Append("AND (COUNT_RESIGN_FAILED IS NULL OR COUNT_RESIGN_FAILED = 0) ")
                .Append("AND CREATE_TIME BETWEEN :param1 AND :param2 ").ToString();

                List<Document> documents = DAOWorker.SqlDAO.GetSql<Document>(sql, offlineSignDateBefore.Value, currentTime.Value);

                LogSystem.Info("ReSignOfflineProcessor. CountDocument: " + (documents != null ? documents.Count : 0));

                if (IsNotNullOrEmpty(documents))
                {
                    EmrSignFilterQuery signFilter = new EmrSignFilterQuery();
                    signFilter.DOCUMENT_IDs = documents.Select(s => s.ID).ToList();
                    signFilter.SIGN_STT_ID = IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING;
                    List<EMR_SIGN> emrSigns = new GetDocumentBusiness().Get<List<EMR_SIGN>>(signFilter);

                    EmrOfflineSignFilterQuery offlineSignFilter = new EmrOfflineSignFilterQuery();
                    offlineSignFilter.TDL_DOCUMENT_IDs = documents.Select(s => s.ID).ToList();
                    offlineSignFilter.SIGN_STT_IDs = new List<long>()
                    {
                        IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING,
                        IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__FAILED
                    };
                    List<EMR_OFFLINE_SIGN> emrOfflineSigns = new GetDocumentBusiness().Get<List<EMR_OFFLINE_SIGN>>(offlineSignFilter);

                    LogSystem.Info("ReSignOfflineProcessor. CountSign: " + (emrSigns != null ? emrSigns.Count : 0));
                    LogSystem.Info("ReSignOfflineProcessor. CountOfflineSign: " + (emrOfflineSigns != null ? emrOfflineSigns.Count : 0));

                    if (IsNotNullOrEmpty(emrSigns) && IsNotNullOrEmpty(emrOfflineSigns))
                    {
                        var Groups = emrSigns.GroupBy(g => g.DOCUMENT_ID).ToList();

                        foreach (var group in Groups)
                        {
                            try
                            {
                                Document doc = documents.FirstOrDefault(o => o.ID == group.Key);
                                new EmrSignProcessor().Run(doc, emrOfflineSigns, group.ToList());
                            }
                            catch (Exception ex)
                            {
                                Inventec.Common.Logging.LogSystem.Error(ex);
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
