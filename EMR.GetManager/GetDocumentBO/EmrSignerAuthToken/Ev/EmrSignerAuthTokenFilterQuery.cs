using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetDocumentBO.EmrSignerAuthToken.Ev
{
    public class EmrSignerAuthTokenFilterQuery : EmrSignerAuthTokenFilter
    {
        public EmrSignerAuthTokenFilterQuery() : base() { }
        internal List<System.Linq.Expressions.Expression<Func<EMR_SIGNER_AUTH_TOKEN, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<EMR_SIGNER_AUTH_TOKEN, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrSignerAuthTokenSO Query()
        {
            EmrSignerAuthTokenSO search = new EmrSignerAuthTokenSO();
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
                if (this.CREATE_TIME_FROM__GREATER.HasValue)
                {
                    listExpression.Add(o => o.CREATE_TIME.Value > this.CREATE_TIME_FROM__GREATER.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.CREATE_TIME_TO__LESS.HasValue)
                {
                    listExpression.Add(o => o.CREATE_TIME.Value < this.CREATE_TIME_TO__LESS.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_FROM__GREATER.HasValue)
                {
                    listExpression.Add(o => o.MODIFY_TIME.Value > this.MODIFY_TIME_FROM__GREATER.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_TO__LESS.HasValue)
                {
                    listExpression.Add(o => o.MODIFY_TIME.Value < this.MODIFY_TIME_TO__LESS.Value);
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
                if (this.IDs != null)
                {
                    listExpression.Add(o => this.IDs.Contains(o.ID));
                }
                #endregion

                if (this.EXPIRED_TIME_FROM.HasValue)
                {
                    listExpression.Add(o => o.EXPIRED_TIME.Value >= this.EXPIRED_TIME_FROM.Value);
                }
                if (this.EXPIRED_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.EXPIRED_TIME.Value <= this.EXPIRED_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.LOGINNAME))
                {
                    listExpression.Add(o => o.LOGINNAME == this.LOGINNAME);
                }
                if (this.HSM_TYPE.HasValue)
                {
                    listExpression.Add(o => o.HSM_TYPE == this.HSM_TYPE.Value);
                }

                search.listEmrSignerAuthTokenExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<EMR_SIGNER_AUTH_TOKEN>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listEmrSignerAuthTokenExpression.Clear();
                search.listEmrSignerAuthTokenExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
