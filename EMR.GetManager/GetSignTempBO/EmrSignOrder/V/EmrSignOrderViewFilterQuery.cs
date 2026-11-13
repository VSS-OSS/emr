using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.UTILITY;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;

namespace EMR.GetManager.GetSignTempBO.EmrSignOrder.V
{
    public class EmrSignOrderViewFilterQuery : EmrSignOrderViewFilter
    {
        public EmrSignOrderViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_EMR_SIGN_ORDER, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_SIGN_ORDER, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrSignOrderSO Query()
        {
            EmrSignOrderSO search = new EmrSignOrderSO();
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


                if (this.SIGN_TEMP_ID.HasValue)
                {
                    listExpression.Add(o => o.SIGN_TEMP_ID == this.SIGN_TEMP_ID.Value);
                }
                if (this.SIGN_TEMP_IDs != null)
                {
                    listExpression.Add(o => this.SIGN_TEMP_IDs.Contains(o.SIGN_TEMP_ID));
                }
                if (this.SIGNER_ID.HasValue)
                {
                    listExpression.Add(o => o.SIGNER_ID.HasValue && o.SIGNER_ID.Value == this.SIGNER_ID.Value);
                }
                if (this.SIGNER_IDs != null)
                {
                    listExpression.Add(o => o.SIGNER_ID.HasValue && this.SIGNER_IDs.Contains(o.SIGNER_ID.Value));
                }
                if (this.IS_PATIENT_SIGN.HasValue)
                {
                    if (this.IS_PATIENT_SIGN.Value)
                    {
                        listExpression.Add(o => o.IS_PATIENT_SIGN.HasValue && o.IS_PATIENT_SIGN.Value == Constant.IS_TRUE);
                    }
                    else
                    {
                        listExpression.Add(o => !o.IS_PATIENT_SIGN.HasValue || o.IS_PATIENT_SIGN.Value != Constant.IS_TRUE);
                    }
                }

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listExpression.Add(o => o.APP_CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.APP_MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.GROUP_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.DEPARTMENT_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.LOGINNAME.ToLower().Contains(this.KEY_WORD)
                        || o.SIGN_TEMP_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.SIGN_TEMP_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.TITLE.ToLower().Contains(this.KEY_WORD)
                        || o.USERNAME.ToLower().Contains(this.KEY_WORD)
                        );
                }

                search.listVEmrSignOrderExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<V_EMR_SIGN_ORDER>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVEmrSignOrderExpression.Clear();
                search.listVEmrSignOrderExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
