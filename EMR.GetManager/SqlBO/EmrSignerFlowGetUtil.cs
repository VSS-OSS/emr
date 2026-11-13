using EMR.DAO.Base;
using EMR.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.SqlBO
{
    public class EmrSignerFlowGetUtil
    {
        public static List<decimal> GetFlowIdByLoginname(string loginname)
        {
            List<decimal> result = new List<decimal>();
            try
            {
                result = DAOWorker.SqlDAO.GetSql<decimal>("SELECT FLOW_ID FROM V_EMR_SIGNER_FLOW WHERE LOGINNAME = :param1", loginname);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = new List<decimal>();
            }
            return result;
        }

        public static List<long> GetLongFlowIdByLoginname(string loginname)
        {
            List<long> result = new List<long>();
            try
            {
                List<Task> taskall = new List<Task>();
                Task newFlow = Task.Factory.StartNew(
                    (object data) =>
                    {
                        //FLOW_ID theo danh mục mới gắn với EMR_SIGN
                        StringBuilder sql = new StringBuilder();
                        sql.Append("SELECT ");
                        sql.Append("SIGN.FLOW_ID ");
                        sql.Append("FROM EMR_SIGN SIGN ");
                        sql.Append("JOIN EMR_DOCUMENT DOC ON  DOC.ID = SIGN.DOCUMENT_ID ");
                        sql.Append("WHERE INSTR(',' || SIGN.UN_SIGNERS || ',', ',' || :param1 || ',') > 0 ");
                        sql.Append("AND SIGN.FLOW_ID IS NOT NULL ");
                        sql.Append("AND SIGN.SIGN_DATE IS NULL ");
                        sql.Append("AND SIGN.IS_SIGNING IS NULL ");
                        sql.Append("AND (DOC.NEXT_FLOW_ID = SIGN.FLOW_ID  OR (DOC.IS_SIGN_PARALLEL = 1 AND INSTR(',' || DOC.UN_SIGNERS || ',', ',' ||SIGN.FLOW_ID || ',') > 0)) ");
                        var newFlowIds = DAOWorker.SqlDAO.GetSql<long>(sql.ToString(), data.ToString());
                        if (newFlowIds != null && newFlowIds.Count > 0)
                        {
                            newFlowIds = newFlowIds.Distinct().ToList();
                            result.AddRange(newFlowIds);
                        }
                    },
                    loginname);
                taskall.Add(newFlow);

                Task oldFlow = Task.Factory.StartNew(
                    (object data) =>
                    {
                        //FLOW_ID theo danh mục cũ không gắn tài khoản trong EMR_SIGN
                        StringBuilder sql = new StringBuilder();
                        sql = new StringBuilder();
                        sql.Append("SELECT ");
                        sql.Append("FLOW.FLOW_ID ");
                        sql.Append("FROM V_EMR_SIGNER_FLOW FLOW ");
                        sql.Append("JOIN EMR_SIGN SIGN ON FLOW.FLOW_ID = SIGN.FLOW_ID ");
                        sql.Append("WHERE FLOW.LOGINNAME = :param1 ");
                        sql.Append("AND SIGN.SIGN_DATE IS NULL ");
                        sql.Append("AND SIGN.IS_SIGNING IS NULL ");
                        sql.Append("AND SIGN.UN_SIGNERS IS NULL ");
                        var oldFlowIds = DAOWorker.SqlDAO.GetSql<long>(sql.ToString(), data.ToString());
                        if (oldFlowIds != null && oldFlowIds.Count > 0)
                        {
                            oldFlowIds = oldFlowIds.Distinct().ToList();
                            result.AddRange(oldFlowIds);
                        }
                    },
                    loginname);
                taskall.Add(oldFlow);
                Task.WaitAll(taskall.ToArray());

                result = result.Distinct().ToList();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = new List<long>();
            }
            return result;
        }
    }
}
