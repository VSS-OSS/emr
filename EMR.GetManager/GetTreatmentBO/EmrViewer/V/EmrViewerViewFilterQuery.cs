using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;

namespace EMR.GetManager.GetTreatmentBO.EmrViewer.V
{
    public class EmrViewerViewFilterQuery : EmrViewerViewFilter
    {
        public EmrViewerViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_EMR_VIEWER, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_VIEWER, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrViewerSO Query()
        {
            EmrViewerSO search = new EmrViewerSO();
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
                    listExpression.Add(o => o.TREATMENT_ID == this.TREATMENT_ID.Value);
                }
                if (this.TREATMENT_IDs != null)
                {
                    listExpression.Add(o => this.TREATMENT_IDs.Contains(o.TREATMENT_ID));
                }

                if (!String.IsNullOrWhiteSpace(this.APPROVAL_LOGINNAME__EXACT))
                {
                    listExpression.Add(o => o.APPROVAL_LOGINNAME == this.APPROVAL_LOGINNAME__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.DEPARTMENT_CODE__EXACT))
                {
                    listExpression.Add(o => o.DEPARTMENT_CODE == this.DEPARTMENT_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.REQUEST_LOGINNAME__EXACT))
                {
                    listExpression.Add(o => o.REQUEST_LOGINNAME == this.REQUEST_LOGINNAME__EXACT);
                }

                if (this.APPROVAL_TIME_FROM.HasValue)
                {
                    listExpression.Add(o => o.APPROVAL_TIME.HasValue && o.APPROVAL_TIME.Value >= this.APPROVAL_TIME_FROM.Value);
                }
                if (this.APPROVAL_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.APPROVAL_TIME.HasValue && o.APPROVAL_TIME.Value <= this.APPROVAL_TIME_TO.Value);
                }
                if (this.FINISH_TIME_FROM.HasValue)
                {
                    listExpression.Add(o => o.FINISH_TIME.HasValue && o.FINISH_TIME.Value >= this.FINISH_TIME_FROM.Value);
                }
                if (this.FINISH_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.FINISH_TIME.HasValue && o.FINISH_TIME.Value <= this.FINISH_TIME_TO.Value);
                }
                if (this.REQUEST_FINISH_TIME_FROM.HasValue)
                {
                    listExpression.Add(o => o.REQUEST_FINISH_TIME >= this.REQUEST_FINISH_TIME_FROM.Value);
                }
                if (this.REQUEST_FINISH_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.REQUEST_FINISH_TIME <= this.REQUEST_FINISH_TIME_TO.Value);
                }
                if (!String.IsNullOrWhiteSpace(this.DATA_STORE_CODE__EXACT))
                {
                    listExpression.Add(o => o.DATA_STORE_CODE == this.DATA_STORE_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.TREATMENT_CODE__EXACT))
                {
                    listExpression.Add(o => o.TREATMENT_CODE == this.TREATMENT_CODE__EXACT);
                }
                if (this.IS_REQUEST.HasValue)
                {
                    if (this.IS_REQUEST.Value)
                    {
                        listExpression.Add(o => !o.REJECT_TIME.HasValue && !o.APPROVAL_TIME.HasValue);
                    }
                    else
                    {
                        listExpression.Add(o => o.REJECT_TIME.HasValue || o.APPROVAL_TIME.HasValue);
                    }
                }
                if (this.IS_APPROVAL.HasValue)
                {
                    if (this.IS_APPROVAL.Value)
                    {
                        listExpression.Add(o => o.APPROVAL_TIME.HasValue);
                    }
                    else
                    {
                        listExpression.Add(o => !o.APPROVAL_TIME.HasValue);
                    }
                }
                if (this.IS_DIS_APPROVAL.HasValue)
                {
                    if (this.IS_DIS_APPROVAL.Value)
                    {
                        listExpression.Add(o => o.REJECT_TIME.HasValue);
                    }
                    else
                    {
                        listExpression.Add(o => !o.REJECT_TIME.HasValue);
                    }
                }

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listExpression.Add(o => o.APP_CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.APP_MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.APPROVAL_LOGINNAME.ToLower().Contains(this.KEY_WORD)
                        || o.APPROVAL_USERNAME.ToLower().Contains(this.KEY_WORD)
                        || o.CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.DEPARTMENT_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.DEPARTMENT_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.GROUP_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.REQUEST_LOGINNAME.ToLower().Contains(this.KEY_WORD)
                        || o.REQUEST_USERNAME.ToLower().Contains(this.KEY_WORD)
                        );
                }

                search.listVEmrViewerExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<V_EMR_VIEWER>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVEmrViewerExpression.Clear();
                search.listVEmrViewerExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
