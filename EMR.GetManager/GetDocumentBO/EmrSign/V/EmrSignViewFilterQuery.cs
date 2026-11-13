using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.GetManager.SqlBO;
using EMR.UTILITY;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;

namespace EMR.GetManager.GetDocumentBO.EmrSign.V
{
    public class EmrSignViewFilterQuery : EmrSignViewFilter
    {
        public List<decimal> CURRENT_FLOW_IDS { get; set; }

        public EmrSignViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_EMR_SIGN, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_SIGN, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrSignSO Query()
        {
            EmrSignSO search = new EmrSignSO();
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

                if (this.DOCUMENT_ID.HasValue)
                {
                    listExpression.Add(o => o.DOCUMENT_ID == this.DOCUMENT_ID.Value);
                }
                if (this.DOCUMENT_IDs != null)
                {
                    listExpression.Add(o => this.DOCUMENT_IDs.Contains(o.DOCUMENT_ID));
                }
                if (this.VERSION_ID.HasValue)
                {
                    listExpression.Add(o => o.VERSION_ID.HasValue && o.VERSION_ID.Value == this.VERSION_ID.Value);
                }
                if (this.VERSION_IDs != null)
                {
                    listExpression.Add(o => o.VERSION_ID.HasValue && this.VERSION_IDs.Contains(o.VERSION_ID.Value));
                }
                if (this.FLOW_ID.HasValue)
                {
                    listExpression.Add(o => o.FLOW_ID.HasValue && o.FLOW_ID.Value == this.FLOW_ID.Value);
                }
                if (this.FLOW_IDs != null)
                {
                    listExpression.Add(o => o.FLOW_ID.HasValue && this.FLOW_IDs.Contains(o.FLOW_ID.Value));
                }

                if (this.REJECT_DATE_FROM.HasValue)
                {
                    listExpression.Add(o => o.REJECT_DATE.HasValue && o.REJECT_DATE.Value >= this.REJECT_DATE_FROM);
                }
                if (this.REJECT_DATE_TO.HasValue)
                {
                    listExpression.Add(o => o.REJECT_DATE.HasValue && o.REJECT_DATE.Value <= this.REJECT_DATE_TO);
                }
                if (this.REJECT_TIME_FROM.HasValue)
                {
                    listExpression.Add(o => o.REJECT_TIME.HasValue && o.REJECT_TIME.Value >= this.REJECT_TIME_FROM);
                }
                if (this.REJECT_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.REJECT_TIME.HasValue && o.REJECT_TIME.Value <= this.REJECT_TIME_TO);
                }
                if (this.SIGN_DATE_FROM.HasValue)
                {
                    listExpression.Add(o => o.SIGN_DATE.HasValue && o.SIGN_DATE.Value >= this.SIGN_DATE_FROM);
                }
                if (this.SIGN_DATE_TO.HasValue)
                {
                    listExpression.Add(o => o.SIGN_DATE.HasValue && o.SIGN_DATE.Value <= this.SIGN_DATE_TO);
                }
                if (this.SIGN_TIME_FROM.HasValue)
                {
                    listExpression.Add(o => o.SIGN_TIME.HasValue && o.SIGN_TIME.Value >= this.SIGN_TIME_FROM);
                }
                if (this.SIGN_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.SIGN_TIME.HasValue && o.SIGN_TIME.Value <= this.SIGN_TIME_TO);
                }

                if (!String.IsNullOrWhiteSpace(this.DEPARTMENT_CODE__EXACT))
                {
                    listExpression.Add(o => o.DEPARTMENT_CODE == this.DEPARTMENT_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.LOGINNAME__EXACT))
                {
                    listExpression.Add(o => o.LOGINNAME == this.LOGINNAME__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.PATIENT_CODE__EXACT))
                {
                    listExpression.Add(o => o.PATIENT_CODE == this.PATIENT_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.FLOW_CODE__EXACT))
                {
                    listExpression.Add(o => o.FLOW_CODE == this.FLOW_CODE__EXACT);
                }

                if (this.HAS_SIGN_TIME.HasValue)
                {
                    if (this.HAS_SIGN_TIME.Value)
                    {
                        listExpression.Add(o => o.SIGN_TIME.HasValue);
                    }
                    else
                    {
                        listExpression.Add(o => !o.SIGN_TIME.HasValue);
                    }
                }

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listExpression.Add(o => o.APP_CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.APP_MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.DEPARTMENT_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.DEPARTMENT_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.FIRST_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.GROUP_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.LAST_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.LOGINNAME.ToLower().Contains(this.KEY_WORD)
                        || o.MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.PATIENT_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.REJECT_REASON.ToLower().Contains(this.KEY_WORD)
                        || o.TITLE.ToLower().Contains(this.KEY_WORD)
                        || o.USERNAME.ToLower().Contains(this.KEY_WORD)
                        || o.VIR_PATIENT_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.FLOW_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.FLOW_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.ROOM_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.ROOM_TYPE_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.ROOM_NAME.ToLower().Contains(this.KEY_WORD)
                        );
                }

                search.listVEmrSignExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<V_EMR_SIGN>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVEmrSignExpression.Clear();
                search.listVEmrSignExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
