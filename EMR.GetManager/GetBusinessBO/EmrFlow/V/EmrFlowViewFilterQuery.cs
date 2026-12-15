using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.UTILITY;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;

namespace EMR.GetManager.GetBusinessBO.EmrFlow.V
{
    public class EmrFlowViewFilterQuery : EmrFlowViewFilter
    {
        public EmrFlowViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_EMR_FLOW, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_FLOW, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrFlowSO Query()
        {
            EmrFlowSO search = new EmrFlowSO();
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

                // 34483: thứ tự ký đã xóa mềm không hiện ở danh sách; tra theo ID/IDs vẫn lấy được
                if (!this.ID.HasValue && this.IDs == null)
                {
                    listExpression.Add(o => !o.IS_DELETE.HasValue || o.IS_DELETE.Value != 1);
                }

                if (this.BUSINESS_ID.HasValue)
                {
                    listExpression.Add(o => o.BUSINESS_ID == this.BUSINESS_ID.Value);
                }
                if (this.BUSINESS_IDs != null)
                {
                    listExpression.Add(o => this.BUSINESS_IDs.Contains(o.BUSINESS_ID));
                }

                if (!String.IsNullOrWhiteSpace(this.FLOW_CODE__EXACT))
                {
                    listExpression.Add(o => o.FLOW_CODE == this.FLOW_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.ROOM_CODE__EXACT))
                {
                    listExpression.Add(o => o.ROOM_CODE == this.ROOM_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.ROOM_TYPE_CODE__EXACT))
                {
                    listExpression.Add(o => o.ROOM_TYPE_CODE == this.ROOM_TYPE_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.BUSINESS_CODE__EXACT))
                {
                    listExpression.Add(o => o.BUSINESS_CODE == this.BUSINESS_CODE__EXACT);
                }
                if(this.IS_TEMP.HasValue)
                {
                    listExpression.Add(o => o.IS_TEMP == this.IS_TEMP);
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
                        );
                }


                search.listVEmrFlowExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<V_EMR_FLOW>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVEmrFlowExpression.Clear();
                search.listVEmrFlowExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
