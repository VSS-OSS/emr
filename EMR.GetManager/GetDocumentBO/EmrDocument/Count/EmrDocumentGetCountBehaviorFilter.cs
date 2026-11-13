using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.GetManager.SqlBO;
using EMR.SDO;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetDocumentBO.EmrDocument.Count
{
    class EmrDocumentGetCountBehaviorFilter : BusinessBase, IGet
    {
        private EmrDocumentCountFilter filter;

        internal EmrDocumentGetCountBehaviorFilter(EmrDocumentCountFilter data)
            : base()
        {
            this.filter = data;
        }

        internal EmrDocumentGetCountBehaviorFilter(CommonParam param, EmrDocumentCountFilter data)
            : base(param)
        {
            this.filter = data;
        }

        object IGet.Get()
        {
            object result = null;
            try
            {
                if (!String.IsNullOrWhiteSpace(filter.LOGINNAME))
                {
                    string sql = "";
                    List<long> flowIds = EmrSignerFlowGetUtil.GetLongFlowIdByLoginname(filter.LOGINNAME);

                    // Tất cả giá trị đều bind variable. Oracle (EF) bind theo tên -> :param1 dùng lại nhiều lần OK.
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    sqlParams["param1"] = filter.LOGINNAME;

                    string addFilter = "";
                    string joinFilter = "";

                    #region filter sql
                    if (this.filter.CREATE_DATE__EQUAL.HasValue)
                    {
                        addFilter += " AND DOC.CREATE_DATE = :CD_EQ";
                        sqlParams["CD_EQ"] = this.filter.CREATE_DATE__EQUAL.Value;
                    }

                    if (this.filter.CREATE_DATE_FROM.HasValue)
                    {
                        addFilter += " AND DOC.CREATE_DATE >= :CD_FROM";
                        sqlParams["CD_FROM"] = this.filter.CREATE_DATE_FROM.Value;
                    }

                    if (this.filter.CREATE_DATE_TO.HasValue)
                    {
                        addFilter += " AND DOC.CREATE_DATE <= :CD_TO";
                        sqlParams["CD_TO"] = this.filter.CREATE_DATE_TO.Value;
                    }

                    // Điều kiện lưu trữ phải khớp ĐÚNG với danh sách văn bản
                    // (EmrDocumentGetViewBehaviorFilterQuery.BuildStoreTimeCondition), nếu không
                    // badge đếm sẽ lệch số dòng danh sách thật.
                    // - NGOẠI LỆ IS_ALLOW_EDIT_WHEN_STORED = 1: loại văn bản cho phép tạo/sửa/ký khi
                    //   bệnh án đã lưu trữ vẫn được đếm (danh sách vẫn hiển thị chúng).
                    // - LEFT JOIN (không phải JOIN): văn bản có TREATMENT_ID không khớp bệnh án nào
                    //   coi như chưa lưu trữ, không bị loại khỏi tổng số.
                    // Literal "1" cố định -> không có nguy cơ SQL injection.
                    if (this.filter.IS_STORE_TIME_NOT_NULL.HasValue)
                    {
                        joinFilter = " LEFT JOIN EMR_TREATMENT TREA ON DOC.TREATMENT_ID = TREA.ID";
                        string allowEditWhenStored = " EXISTS (SELECT 1 FROM EMR_DOCUMENT_TYPE DT"
                            + " WHERE DT.ID = DOC.DOCUMENT_TYPE_ID AND DT.IS_ALLOW_EDIT_WHEN_STORED = 1) ";
                        addFilter += this.filter.IS_STORE_TIME_NOT_NULL.Value
                            ? " AND (TREA.STORE_TIME IS NOT NULL AND NOT" + allowEditWhenStored + ")"
                            : " AND (TREA.STORE_TIME IS NULL OR" + allowEditWhenStored + ")";
                    }
                    #endregion

                    // Build mệnh đề IN (NEXT_FLOW_ID) bằng bind variable, dùng lại cho cả 2 vị trí trong SQL.
                    string inClause = null;
                    if (IsNotNullOrEmpty(flowIds))
                    {
                        var inResult = new EMR.DAO.Sql.SqlBuildResult();
                        DAOWorker.SqlDAO.BuildInClause(inResult, "DOC.NEXT_FLOW_ID", "NFID", flowIds, -1L);
                        inClause = inResult.Conditions[0];
                        foreach (var p in inResult.Parameters)
                            sqlParams[p.Key] = p.Value;
                    }

                    StringBuilder sb = new StringBuilder()
                    .Append("SELECT ")
                    .Append("COALESCE(SUM(CASE WHEN DOC.IS_DELETE = 0 AND DOC.REJECTER = :param1 THEN 1 ELSE 0 END),0) AS RejectedCount, ")
                    .Append("COALESCE(SUM(CASE WHEN DOC.IS_DELETE = 0 AND DOC.CREATOR = :param1 THEN 1 ELSE 0 END),0) AS CreatorCount, ")
                    .Append("COALESCE(SUM(CASE WHEN DOC.IS_DELETE = 0 AND INSTR(',' || DOC.SIGNERS || ',', ',' || :param1 || ',') > 0 THEN 1 ELSE 0 END),0) AS SignedCount, ")
                    .Append("COALESCE(SUM(CASE WHEN DOC.CANCEL_LOGINNAME = :param1 THEN 1 ELSE 0 END),0) AS DocumentCancelCount, ");

                    if (inClause != null)
                    {
                        sb.Append("COALESCE(SUM(CASE WHEN DOC.IS_DELETE = 0 AND (DOC.COUNT_RESIGN_FAILED IS NULL OR DOC.COUNT_RESIGN_FAILED <= 0) AND DOC.REJECTER IS NULL AND (DOC.NEXT_SIGNER = :param1 OR (DOC.IS_SIGN_PARALLEL = 1 AND INSTR(',' || DOC.UN_SIGNERS || ',', ',' || :param1 || ',') > 0) OR " + inClause + ") THEN 1 ELSE 0 END),0) AS WaitingSignCount ");
                    }
                    else
                    {
                        sb.Append("COALESCE(SUM(CASE WHEN DOC.IS_DELETE = 0 AND (DOC.COUNT_RESIGN_FAILED IS NULL OR DOC.COUNT_RESIGN_FAILED <= 0) AND DOC.REJECTER IS NULL AND (DOC.NEXT_SIGNER = :param1 OR (DOC.IS_SIGN_PARALLEL = 1 AND INSTR(',' || DOC.UN_SIGNERS || ',', ',' || :param1 || ',') > 0)) THEN 1 ELSE 0 END),0) AS WaitingSignCount ");
                    }

                    //from
                    sb.Append(" FROM EMR_DOCUMENT DOC ");
                    if (!String.IsNullOrEmpty(joinFilter))
                    {
                        sb.Append(joinFilter);
                    }

                    //where
                    sb.Append(" WHERE 1=1 ");
                    if (!String.IsNullOrEmpty(addFilter))
                    {
                        sb.Append(addFilter);
                    }

                    if (inClause != null)
                    {
                        sb.Append(" AND ( ( DOC.IS_DELETE = 0 AND ( DOC.REJECTER = :param1 OR DOC.CREATOR = :param1 OR INSTR(',' || DOC.SIGNERS || ',', ',' || :param1 || ',') > 0 OR ( (DOC.COUNT_RESIGN_FAILED IS NULL OR DOC.COUNT_RESIGN_FAILED <= 0 ) AND DOC.REJECTER IS NULL AND (DOC.NEXT_SIGNER = :param1 OR ( DOC.IS_SIGN_PARALLEL = 1 AND INSTR(',' || DOC.UN_SIGNERS || ',', ',' || :param1 || ',') > 0) OR " + inClause + ") ) ) ) OR DOC.CANCEL_LOGINNAME = :param1 )");
                    }
                    else
                    {
                        sb.Append(" AND ( (DOC.IS_DELETE = 0 AND  (DOC.REJECTER = :param1 OR DOC.CREATOR = :param1 OR INSTR(',' || DOC.SIGNERS || ',', ',' || :param1 || ',') > 0 OR  ((DOC.COUNT_RESIGN_FAILED IS NULL OR DOC.COUNT_RESIGN_FAILED <= 0 ) AND DOC.REJECTER IS NULL AND (DOC.NEXT_SIGNER = :param1  OR ( DOC.IS_SIGN_PARALLEL = 1 AND INSTR(',' || DOC.UN_SIGNERS || ',', ',' || :param1 || ',') > 0)) ) ) ) OR DOC.CANCEL_LOGINNAME = :param1 )");
                    }

                    sql = sb.ToString();

                    // FIX ORA-01008: EF + Oracle.ManagedDataAccess bind tham số theo VỊ TRÍ
                    // (BindByName = false), KHÔNG theo tên. Câu SQL này tái sử dụng :param1 nhiều
                    // lần và chèn mệnh đề IN (:NFID_x) ở 2 vị trí => số placeholder > số tham số
                    // trong dictionary => "not all variables bound".
                    // Chuẩn hóa: đổi mỗi :name thành 1 bind DUY NHẤT theo đúng thứ tự xuất hiện,
                    // đồng thời gom giá trị theo đúng thứ tự đó rồi truyền qua overload object[]
                    // (overload này bind theo vị trí). An toàn vì SQL không chứa ':' trong literal.
                    List<object> orderedValues = new List<object>();
                    string boundSql = System.Text.RegularExpressions.Regex.Replace(
                        sql,
                        ":(\\w+)",
                        m =>
                        {
                            object val;
                            if (!sqlParams.TryGetValue(m.Groups[1].Value, out val))
                                return m.Value; // không phải tham số đã khai báo -> giữ nguyên
                            orderedValues.Add(val);
                            return ":b" + orderedValues.Count;
                        });

                    LogSystem.Info("SQL: " + boundSql);
                    EmrDocumentCountSDO sdo = DAOWorker.SqlDAO.GetSqlSingle<EmrDocumentCountSDO>(boundSql, orderedValues.ToArray());
                    result = sdo;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
                param.HasException = true;
            }
            return result;
        }
    }
}
