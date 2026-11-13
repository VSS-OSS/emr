using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.UTILITY;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.GetManager.GetSignerBO.EmrSigner.Ev
{
    public class EmrSignerFilterQuery : EmrSignerFilter
    {
        public EmrSignerFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<EMR_SIGNER, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<EMR_SIGNER, bool>>>();
        internal List<string> listExpressionSql = new List<string>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrSignerSO Query()
        {
            EmrSignerSO search = new EmrSignerSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listExpression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                if (this.IDs != null && this.IDs.Count > 0)
                {
                    listExpression.Add(o => this.IDs.Contains(o.ID));
                }
                #endregion

                if (!String.IsNullOrWhiteSpace(this.LOGINNAME__EXACT))
                {
                    listExpression.Add(o => o.LOGINNAME == this.LOGINNAME__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.DEPARTMENT_CODE__EXACT))
                {
                    listExpression.Add(o => o.DEPARTMENT_CODE == this.DEPARTMENT_CODE__EXACT);
                }
                if (this.LOGINNAMEs != null)
                {
                    listExpression.Add(o => o.LOGINNAME != null && this.LOGINNAMEs.Contains(o.LOGINNAME));
                }

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listExpression.Add(o => o.APP_CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.APP_MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.DEPARTMENT_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.DEPARTMENT_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.GROUP_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.LOGINNAME.ToLower().Contains(this.KEY_WORD)
                        || o.MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.TITLE.ToLower().Contains(this.KEY_WORD)
                        || o.USERNAME.ToLower().Contains(this.KEY_WORD)
                        );
                }

                search.listEmrSignerExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<EMR_SIGNER>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listEmrSignerExpression.Clear();
                search.listEmrSignerExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }


        /// <summary>
        /// Build điều kiện WHERE dùng bind variable (thay cho ToQuery() nối chuỗi).
        /// Mọi giá trị (ID, danh sách ID, ngày, chuỗi) đều được tham số hóa -> tránh SQL injection.
        /// </summary>
        internal EMR.DAO.Sql.SqlBuildResult ToQueryBuild()
        {
            var r = new EMR.DAO.Sql.SqlBuildResult();
            try
            {
                EMR.DAO.Sql.SqlDAO sqlHelper = new EMR.DAO.Sql.SqlDAO();

                #region Abstract Base
                if (this.ID.HasValue)
                    sqlHelper.AddParam(r, "ID = :ID", "ID", this.ID.Value);

                if (this.IS_ACTIVE.HasValue)
                    sqlHelper.AddParam(r, "IS_ACTIVE = :IS_ACTIVE", "IS_ACTIVE", this.IS_ACTIVE.Value);

                if (this.CREATE_TIME_FROM.HasValue)
                    sqlHelper.AddParam(r, "CREATE_TIME >= :CT_FROM", "CT_FROM", this.CREATE_TIME_FROM.Value);

                if (this.CREATE_TIME_TO.HasValue)
                    sqlHelper.AddParam(r, "CREATE_TIME <= :CT_TO", "CT_TO", this.CREATE_TIME_TO.Value);

                if (this.MODIFY_TIME_FROM.HasValue)
                    sqlHelper.AddParam(r, "MODIFY_TIME >= :MT_FROM", "MT_FROM", this.MODIFY_TIME_FROM.Value);

                if (this.MODIFY_TIME_TO.HasValue)
                    sqlHelper.AddParam(r, "MODIFY_TIME <= :MT_TO", "MT_TO", this.MODIFY_TIME_TO.Value);

                if (!String.IsNullOrEmpty(this.CREATOR))
                    sqlHelper.AddParam(r, "CREATOR = :CREATOR", "CREATOR", this.CREATOR);

                if (!String.IsNullOrEmpty(this.MODIFIER))
                    sqlHelper.AddParam(r, "MODIFIER = :MODIFIER", "MODIFIER", this.MODIFIER);

                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                    sqlHelper.AddParam(r, "GROUP_CODE = :GROUP_CODE", "GROUP_CODE", this.GROUP_CODE);

                if (this.IDs != null && this.IDs.Count > 0)
                    sqlHelper.BuildInClause(r, "ID", "ID_IN", this.IDs, -1L);
                #endregion

                if (!String.IsNullOrWhiteSpace(this.LOGINNAME__EXACT))
                    sqlHelper.AddParam(r, "LOGINNAME = :LOGINNAME__EXACT", "LOGINNAME__EXACT", this.LOGINNAME__EXACT);

                if (!String.IsNullOrWhiteSpace(this.DEPARTMENT_CODE__EXACT))
                    sqlHelper.AddParam(r, "DEPARTMENT_CODE = :DEPARTMENT_CODE__EXACT", "DEPARTMENT_CODE__EXACT", this.DEPARTMENT_CODE__EXACT);

                if (this.LOGINNAMEs != null && this.LOGINNAMEs.Count > 0)
                    sqlHelper.BuildInClause(r, "LOGINNAME", "LOGINNAME_IN", this.LOGINNAMEs, "__DUMMY__");

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    sqlHelper.AddKeywordOr(r, "KW", this.KEY_WORD,
                        "CREATOR", "MODIFIER", "DEPARTMENT_CODE", "DEPARTMENT_NAME", "LOGINNAME", "TITLE", "USERNAME");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                r.Conditions.Clear();
                r.Conditions.Add("1=0");
            }
            return r;
        }
    }
}
