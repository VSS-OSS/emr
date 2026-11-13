using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.EmrDocumentScanedBO.EmrDocumentScaned.Scan
{
    public class EmrDocumentScanedProcessor
    {
        private static bool IS_RUNNING = false;

        public static void Run()
        {
            try
            {
                if (IS_RUNNING)
                {
                    LogSystem.Info("Tien trinh EmrDocumentScanedProcessor dang duoc chay. Khong cho phep khoi tao tien trinh moi");
                    return;
                }

                IS_RUNNING = true;

                string sql = "SELECT * FROM EMR_TREATMENT WHERE IS_SCANED IS NULL OR IS_SCANED <> 1 ORDER BY TREATMENT_CODE FETCH FIRST 100 ROWS ONLY";

                List<EMR_TREATMENT> treatments = DAOWorker.SqlDAO.GetSql<EMR_TREATMENT>(sql);
                if (treatments != null && treatments.Count > 0)
                {
                    foreach (var item in treatments)
                    {
                        object data = null;
                        new EmrDocumentScanedBusinessObject().Scan<EMR_DOCUMENT_SCANED>(item.TREATMENT_CODE, ref data);
                    }

                    var inResult = new EMR.DAO.Sql.SqlBuildResult();
                    DAOWorker.SqlDAO.BuildInClause(inResult, "ID", "ID_IN", treatments.Select(s => s.ID).ToList(), -1L);
                    string sqlUpdate = "UPDATE EMR_TREATMENT SET IS_SCANED = 1 WHERE " + inResult.Conditions[0];
                    bool rs = DAOWorker.SqlDAO.Execute(sqlUpdate, inResult.Parameters);
                    Inventec.Common.Logging.LogSystem.Info("EmrDocumentScaned: " + rs);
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
