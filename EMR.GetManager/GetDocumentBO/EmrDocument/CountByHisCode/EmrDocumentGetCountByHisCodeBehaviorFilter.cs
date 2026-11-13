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

namespace EMR.GetManager.GetDocumentBO.EmrDocument.CountByHisCode
{
    class EmrDocumentGetCountByHisCodeBehaviorFilter : BusinessBase, IGet
    {
        private EmrDocumentCountByHisCodeFilter filter;

        internal EmrDocumentGetCountByHisCodeBehaviorFilter(EmrDocumentCountByHisCodeFilter data)
            : base()
        {
            this.filter = data;
        }

        internal EmrDocumentGetCountByHisCodeBehaviorFilter(CommonParam param, EmrDocumentCountByHisCodeFilter data)
            : base(param)
        {
            this.filter = data;
        }

        object IGet.Get()
        {
            object result = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(filter.TreatmentCodeExact) && !string.IsNullOrWhiteSpace(filter.HisCode))
                {
                    string addFilter = "";
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                    #region filter sql
                    addFilter += " AND TREATMENT_CODE = :TREATMENT_CODE ";
                    sqlParams["TREATMENT_CODE"] = this.filter.TreatmentCodeExact;

                    // LIKE: ghép wildcard ngoài giá trị bind -> '%' không bị coi là dữ liệu, tránh injection
                    addFilter += " AND HIS_CODE LIKE '%' || :HIS_CODE || '%' ";
                    sqlParams["HIS_CODE"] = this.filter.HisCode;

                    if (this.filter.HasSigner.HasValue)
                    {
                        addFilter += this.filter.HasSigner.Value ? " AND SIGNERS IS NOT NULL " : " AND SIGNERS IS NULL ";
                    }

                    if (this.filter.NotReject.HasValue)
                    {
                        addFilter += this.filter.NotReject.Value ? " AND REJECTER IS NULL " : " AND REJECTER IS NOT NULL ";
                    }

                    if (this.filter.IsFinish.HasValue)
                    {
                        addFilter += this.filter.IsFinish.Value ? " AND NEXT_SIGNER IS NULL " : " AND NEXT_SIGNER IS NOT NULL ";
                    }
                    #endregion

                    StringBuilder sbSql = new StringBuilder();
                    sbSql.AppendFormat("SELECT COUNT(*) FROM EMR_DOCUMENT WHERE IS_DELETE = 0 {0} ", addFilter);
                    string sql = sbSql.ToString();

                    LogSystem.Info("EmrDocument Get CountByHisCode: " + sql);
                    CountByHisCodeSDO sdo = new CountByHisCodeSDO();
                    sdo.Count = DAOWorker.SqlDAO.GetSqlSingle<long?>(sql, sqlParams);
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
