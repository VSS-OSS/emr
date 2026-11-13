using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.UTILITY;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;

namespace EMR.GetManager.GetDocumentBO.EmrDocument.Ev
{
    public class EmrDocumentFilterQuery : EmrDocumentFilter
    {
        public EmrDocumentFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrDocumentSO Query()
        {
            EmrDocumentSO search = new EmrDocumentSO();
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

                if (this.TREATMENT_ID.HasValue)
                {
                    listExpression.Add(o => o.TREATMENT_ID.HasValue && o.TREATMENT_ID == this.TREATMENT_ID.Value);
                }
                if (this.TREATMENT_IDs != null)
                {
                    listExpression.Add(o => o.TREATMENT_ID.HasValue && this.TREATMENT_IDs.Contains(o.TREATMENT_ID.Value));
                }
                if (this.DOCUMENT_TYPE_ID.HasValue)
                {
                    listExpression.Add(o => o.DOCUMENT_TYPE_ID.HasValue && o.DOCUMENT_TYPE_ID.Value == this.DOCUMENT_TYPE_ID.Value);
                }
                if (this.DOCUMENT_TYPE_IDs != null)
                {
                    listExpression.Add(o => o.DOCUMENT_TYPE_ID.HasValue && this.DOCUMENT_TYPE_IDs.Contains(o.DOCUMENT_TYPE_ID.Value));
                }
                if (this.DOCUMENT_GROUP_ID.HasValue)
                {
                    listExpression.Add(o => o.DOCUMENT_GROUP_ID.HasValue && o.DOCUMENT_GROUP_ID.Value == this.DOCUMENT_GROUP_ID.Value);
                }
                if (this.DOCUMENT_GROUP_IDs != null)
                {
                    listExpression.Add(o => o.DOCUMENT_GROUP_ID.HasValue && this.DOCUMENT_GROUP_IDs.Contains(o.DOCUMENT_GROUP_ID.Value));
                }
                if (!String.IsNullOrWhiteSpace(this.DOCUMENT_CODE__EXACT))
                {
                    listExpression.Add(o => o.DOCUMENT_CODE == this.DOCUMENT_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.TREATMENT_CODE__EXACT))
                {
                    listExpression.Add(o => o.TREATMENT_CODE == this.TREATMENT_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.MERGE_CODE__EXACT))
                {
                    listExpression.Add(o => o.MERGE_CODE == this.MERGE_CODE__EXACT);
                }

                if (this.HAS_HEADER_URL.HasValue)
                {
                    if (this.HAS_HEADER_URL.Value)
                    {
                        listExpression.Add(o => o.HEADER_URL != null);
                    }
                    else
                    {
                        listExpression.Add(o => o.HEADER_URL == null);
                    }
                }

                if (this.IS_OUTSIDE_TREATMENT.HasValue)
                {
                    if (this.IS_OUTSIDE_TREATMENT.Value)
                    {
                        listExpression.Add(o => o.IS_OUTSIDE_TREATMENT.HasValue && o.IS_OUTSIDE_TREATMENT == Constant.IS_TRUE);
                    }
                    else
                    {
                        listExpression.Add(o => !o.IS_OUTSIDE_TREATMENT.HasValue || o.IS_OUTSIDE_TREATMENT != Constant.IS_TRUE);
                    }
                }

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listExpression.Add(o => o.APP_CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.APP_MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.DOCUMENT_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.DOCUMENT_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.GROUP_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.TREATMENT_CODE.ToLower().Contains(this.KEY_WORD)
                        );
                }
                if (!String.IsNullOrWhiteSpace(this.HIS_CODE))
                {
                    this.HIS_CODE = this.HIS_CODE.ToLower().Trim();
                    listExpression.Add(o => o.HIS_CODE.ToLower().Contains(this.HIS_CODE));
                }

                search.listEmrDocumentExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<EMR_DOCUMENT>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listEmrDocumentExpression.Clear();
                search.listEmrDocumentExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
