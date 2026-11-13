using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.UTILITY;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;

namespace EMR.GetManager.GetDocumentBO.EmrDocumentType.Ev
{
    public class EmrDocumentTypeFilterQuery : EmrDocumentTypeFilter
    {
        public EmrDocumentTypeFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT_TYPE, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT_TYPE, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrDocumentTypeSO Query()
        {
            EmrDocumentTypeSO search = new EmrDocumentTypeSO();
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

                if (!string.IsNullOrWhiteSpace(this.DOCUMENT_TYPE_CODE__EXACT))
                {
                    listExpression.Add(o => o.DOCUMENT_TYPE_CODE == this.DOCUMENT_TYPE_CODE__EXACT);
                }

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listExpression.Add(o => o.DOCUMENT_TYPE_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.DOCUMENT_TYPE_NAME.ToLower().Contains(this.KEY_WORD)
                        );
                }
                if (this.IS_ALLOW_PATIENT_ISSUE.HasValue && this.IS_ALLOW_PATIENT_ISSUE.Value)
                {
                    listExpression.Add(o => o.IS_ALLOW_PATIENT_ISSUE == Constant.IS_TRUE);
                }
                if (this.IS_ALLOW_PATIENT_ISSUE.HasValue && !this.IS_ALLOW_PATIENT_ISSUE.Value)
                {
                    listExpression.Add(o => !o.IS_ALLOW_PATIENT_ISSUE.HasValue || o.IS_ALLOW_PATIENT_ISSUE != Constant.IS_TRUE);
                }

                search.listEmrDocumentTypeExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<EMR_DOCUMENT_TYPE>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listEmrDocumentTypeExpression.Clear();
                search.listEmrDocumentTypeExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
