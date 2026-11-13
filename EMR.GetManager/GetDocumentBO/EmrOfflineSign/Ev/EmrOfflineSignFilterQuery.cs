using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;

namespace EMR.GetManager.GetDocumentBO.EmrOfflineSign.Ev
{
    public class EmrOfflineSignFilterQuery : EmrOfflineSignFilter
    {
        public EmrOfflineSignFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<EMR_OFFLINE_SIGN, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<EMR_OFFLINE_SIGN, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrOfflineSignSO Query()
        {
            EmrOfflineSignSO search = new EmrOfflineSignSO();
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

                if (this.SIGN_ID.HasValue)
                {
                    listExpression.Add(o => o.SIGN_ID == this.SIGN_ID.Value);
                }
                if (this.SIGN_IDs != null)
                {
                    listExpression.Add(o => this.SIGN_IDs.Contains(o.SIGN_ID));
                }
                if (this.SIGN_STT_ID.HasValue)
                {
                    listExpression.Add(o => o.SIGN_STT_ID == this.SIGN_STT_ID.Value);
                }
                if (this.SIGN_STT_IDs != null)
                {
                    listExpression.Add(o => this.SIGN_STT_IDs.Contains(o.SIGN_STT_ID));
                }
                if (this.TDL_DOCUMENT_ID.HasValue)
                {
                    listExpression.Add(o => o.TDL_DOCUMENT_ID == this.TDL_DOCUMENT_ID.Value);
                }
                if (this.TDL_DOCUMENT_IDs != null)
                {
                    listExpression.Add(o => this.TDL_DOCUMENT_IDs.Contains(o.TDL_DOCUMENT_ID));
                }

                search.listEmrOfflineSignExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<EMR_OFFLINE_SIGN>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listEmrOfflineSignExpression.Clear();
                search.listEmrOfflineSignExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
