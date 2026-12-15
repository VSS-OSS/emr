using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;

namespace EMR.GetManager.GetBusinessBO.EmrFlow.Ev
{
    public class EmrFlowFilterQuery : EmrFlowFilter
    {
        public EmrFlowFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<EMR_FLOW, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<EMR_FLOW, bool>>>();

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

                // 34483: thứ tự ký đã xóa mềm không hiện ở danh sách và không dùng cho văn bản mới; tra theo ID/IDs vẫn lấy được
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

                if (this.NUM_ORDER__EQUAL.HasValue)
                {
                    listExpression.Add(o => o.NUM_ORDER == this.NUM_ORDER__EQUAL.Value);
                }
                if (this.ID__NOT_EQUAL.HasValue)
                {
                    listExpression.Add(o => o.ID != this.ID__NOT_EQUAL.Value);
                }

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listExpression.Add(o => o.APP_CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.APP_MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.FLOW_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.FLOW_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.ROOM_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.ROOM_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.ROOM_TYPE_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.GROUP_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.MODIFIER.ToLower().Contains(this.KEY_WORD)
                        );
                }

                search.listEmrFlowExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<EMR_FLOW>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listEmrFlowExpression.Clear();
                search.listEmrFlowExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
