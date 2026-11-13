using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetSignerBO.EmrSigner.Ev
{
    class EmrSignerGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrSignerFilterQuery filterQuery;

        internal EmrSignerGetBehaviorFilterQuery(EmrSignerFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrSignerGetBehaviorFilterQuery(CommonParam param, EmrSignerFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_SIGNER> result = null;
            try
            {
                // BUILD WHERE (bind variable) thay cho ToQuery() nối chuỗi
                EMR.DAO.Sql.SqlBuildResult where = this.filterQuery.ToQueryBuild();

                string querry = "SELECT {0} FROM EMR_SIGNER";

                if (where.Conditions != null && where.Conditions.Count > 0)
                {
                    querry += " WHERE ";
                    querry += string.Join(" AND ", where.Conditions);
                }

                // ORDER BY: validate qua OrderProcess (whitelist theo property EMR_SIGNER) -> an toàn
                string orderField = this.filterQuery.OrderProcess.GetOrderField<EMR_SIGNER>(this.filterQuery.ORDER_FIELD);
                string orderDirection = this.filterQuery.OrderProcess.GetOrderDirection(this.filterQuery.ORDER_DIRECTION);
                if (!string.IsNullOrWhiteSpace(orderField) && !string.IsNullOrWhiteSpace(orderDirection))
                {
                    querry += string.Format(" ORDER BY {0} {1}", orderField, orderDirection);
                }

                if (param.Start.HasValue && param.Limit.HasValue)
                {
                    param.Count = DAOWorker.SqlDAO.GetSqlSingle<int>(string.Format(querry, "Count(*)"), where.Parameters);

                    var pageParams = new Dictionary<string, object>(where.Parameters);
                    pageParams["OFFSET"] = param.Start.Value;
                    pageParams["LIMIT"] = param.Limit.Value;
                    querry += " OFFSET :OFFSET ROWS FETCH NEXT :LIMIT ROWS ONLY";

                    result = DAOWorker.SqlDAO.GetSql<EMR_SIGNER>(string.Format(querry, "*"), pageParams);
                }
                else
                {
                    result = DAOWorker.SqlDAO.GetSql<EMR_SIGNER>(string.Format(querry, "*"), where.Parameters);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
