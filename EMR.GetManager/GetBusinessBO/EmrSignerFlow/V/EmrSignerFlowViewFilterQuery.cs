using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.UTILITY;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;

namespace EMR.GetManager.GetBusinessBO.EmrSignerFlow.V
{
    public class EmrSignerFlowViewFilterQuery : EmrSignerFlowViewFilter
    {
        public EmrSignerFlowViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_EMR_SIGNER_FLOW, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_SIGNER_FLOW, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrSignerFlowSO Query()
        {
            EmrSignerFlowSO search = new EmrSignerFlowSO();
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

                if (this.FLOW_ID.HasValue)
                {
                    listExpression.Add(o => o.FLOW_ID == this.FLOW_ID.Value);
                }
                if (this.FLOW_IDs != null)
                {
                    listExpression.Add(o => this.FLOW_IDs.Contains(o.FLOW_ID));
                }
                if (this.SIGNER_ID.HasValue)
                {
                    listExpression.Add(o => o.SIGNER_ID == this.SIGNER_ID.Value);
                }
                if (this.SIGNER_IDs != null)
                {
                    listExpression.Add(o => this.SIGNER_IDs.Contains(o.SIGNER_ID));
                }

                if (!String.IsNullOrWhiteSpace(this.BUSINESS_CODE__EXACT))
                {
                    listExpression.Add(o => o.BUSINESS_CODE == this.BUSINESS_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.FLOW_CODE__EXACT))
                {
                    listExpression.Add(o => o.FLOW_CODE == this.FLOW_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.LOGINNAME__EXACT))
                {
                    listExpression.Add(o => o.LOGINNAME == this.LOGINNAME__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.ROOM_CODE__EXACT))
                {
                    listExpression.Add(o => o.ROOM_CODE == this.ROOM_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.ROOM_TYPE_CODE__EXACT))
                {
                    listExpression.Add(o => o.ROOM_TYPE_CODE == this.ROOM_TYPE_CODE__EXACT);
                }

                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToUpper().Trim();
                    listExpression.Add(o => o.BUSINESS_CODE.ToUpper().Contains(this.KEY_WORD)
                        || o.BUSINESS_NAME.ToUpper().Contains(this.KEY_WORD)
                        || o.CREATOR.ToUpper().Contains(this.KEY_WORD)
                        || o.FLOW_CODE.ToUpper().Contains(this.KEY_WORD)
                        || o.FLOW_NAME.ToUpper().Contains(this.KEY_WORD)
                        || o.MODIFIER.ToUpper().Contains(this.KEY_WORD)
                        || o.ROOM_CODE.ToUpper().Contains(this.KEY_WORD)
                        || o.ROOM_NAME.ToUpper().Contains(this.KEY_WORD)
                        || o.ROOM_TYPE_CODE.ToUpper().Contains(this.KEY_WORD)
                        || o.LOGINNAME.ToUpper().Contains(this.KEY_WORD)
                        || o.USERNAME.ToUpper().Contains(this.KEY_WORD)
                        );
                }


                search.listVEmrSignerFlowExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<V_EMR_SIGNER_FLOW>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVEmrSignerFlowExpression.Clear();
                search.listVEmrSignerFlowExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
