using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.UTILITY;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;

namespace EMR.GetManager.GetEmrDocumentPairRuleBO.EmrDocumentPairRule.V
{
    public class EmrDocumentPairRuleViewFilterQuery : EmrDocumentPairRuleViewFilter
    {
        public EmrDocumentPairRuleViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT_PAIR_RULE, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT_PAIR_RULE, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrDocumentPairRuleSO Query()
        {
            EmrDocumentPairRuleSO search = new EmrDocumentPairRuleSO();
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

                
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToUpper().Trim();
                    listExpression.Add(o => o.CREATOR.ToUpper().Contains(this.KEY_WORD)                       
                        || o.MODIFIER.ToUpper().Contains(this.KEY_WORD)                        
                        );
                }


                search.listVEmrDocumentPairRuleExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<V_EMR_DOCUMENT_PAIR_RULE>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVEmrDocumentPairRuleExpression.Clear();
                search.listVEmrDocumentPairRuleExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
