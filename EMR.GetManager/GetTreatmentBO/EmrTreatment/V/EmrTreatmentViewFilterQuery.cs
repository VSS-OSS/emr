using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetTreatmentBO.EmrTreatment.V
{
    public class EmrTreatmentViewFilterQuery : EmrTreatmentViewFilter
    {
        public EmrTreatmentViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_EMR_TREATMENT, bool>>> listEmrTreatmentVExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_TREATMENT, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrTreatmentSO Query()
        {
            EmrTreatmentSO search = new EmrTreatmentSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value && o.VIR_CREATE_DATE >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_FROM__GREATER.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.CREATE_TIME.Value > this.CREATE_TIME_FROM__GREATER.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value && o.VIR_CREATE_DATE.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.CREATE_TIME_TO__LESS.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.CREATE_TIME.Value < this.CREATE_TIME_TO__LESS.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_FROM__GREATER.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.MODIFY_TIME.Value > this.MODIFY_TIME_FROM__GREATER.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_TO__LESS.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.MODIFY_TIME.Value < this.MODIFY_TIME_TO__LESS.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listEmrTreatmentVExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listEmrTreatmentVExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listEmrTreatmentVExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                if (this.IDs != null)
                {
                    listEmrTreatmentVExpression.Add(o => this.IDs.Contains(o.ID));
                }
                #endregion

                if (this.CLINICAL_IN_TIME_FROM.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.CLINICAL_IN_TIME.HasValue && o.CLINICAL_IN_TIME.Value >= this.CLINICAL_IN_TIME_FROM.Value);
                }
                if (this.CLINICAL_IN_TIME_TO.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.CLINICAL_IN_TIME.HasValue && o.CLINICAL_IN_TIME.Value <= this.CLINICAL_IN_TIME_TO.Value);
                }
                if (this.IN_DATE_FROM.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.IN_DATE >= this.IN_DATE_FROM.Value);
                }
                if (this.IN_DATE_TO.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.IN_DATE <= this.IN_DATE_TO.Value);
                }
                if (this.IN_TIME_FROM.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.IN_TIME >= this.IN_TIME_FROM.Value);
                }
                if (this.IN_TIME_TO.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.IN_TIME <= this.IN_TIME_TO.Value);
                }
                if (this.OUT_DATE_FROM.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.OUT_DATE.HasValue && o.OUT_DATE.Value >= this.OUT_DATE_FROM.Value);
                }
                if (this.OUT_DATE_TO.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.OUT_DATE.HasValue && o.OUT_DATE.Value <= this.OUT_DATE_TO.Value);
                }
                if (this.OUT_TIME_FROM.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.OUT_TIME.HasValue && o.OUT_TIME.Value >= this.OUT_TIME_FROM.Value);
                }
                if (this.OUT_TIME_TO.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.OUT_TIME.HasValue && o.OUT_TIME.Value <= this.OUT_TIME_TO.Value);
                }

                if (!String.IsNullOrWhiteSpace(this.BRANCH_CODE__EXACT))
                {
                    listEmrTreatmentVExpression.Add(o => o.BRANCH_CODE == this.BRANCH_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.CURRENT_DEPARTMENT_CODE__EXACT))
                {
                    listEmrTreatmentVExpression.Add(o => o.CURRENT_DEPARTMENT_CODE == this.CURRENT_DEPARTMENT_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.PATIENT_CODE__EXACT))
                {
                    listEmrTreatmentVExpression.Add(o => o.PATIENT_CODE == this.PATIENT_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.TREATMENT_CODE__EXACT))
                {
                    listEmrTreatmentVExpression.Add(o => o.TREATMENT_CODE == this.TREATMENT_CODE__EXACT);
                }

                if (this.APPROVAL_SIGN_STATUS.HasValue)
                {
                    listEmrTreatmentVExpression.Add(o => o.APPROVAL_SIGN_STATUS == this.APPROVAL_SIGN_STATUS.Value);
                }

                if (this.HAS_OUT_TIME.HasValue)
                {
                    if (this.HAS_OUT_TIME.Value)
                    {
                        listEmrTreatmentVExpression.Add(o => o.OUT_TIME.HasValue);
                    }
                    else
                    {
                        listEmrTreatmentVExpression.Add(o => !o.OUT_TIME.HasValue);
                    }
                }

                if (this.HAS_COUNT_NEXT_SIGN.HasValue)
                {
                    if (this.HAS_COUNT_NEXT_SIGN.Value)
                    {
                        listEmrTreatmentVExpression.Add(o => (o.COUNT_NEXT_SIGN.HasValue && o.COUNT_NEXT_SIGN > 0)
                            || (o.COUNT_TYPE_COMPLETE.HasValue && o.COUNT_TYPE_COMPLETE > 0));
                    }
                    else
                    {
                        listEmrTreatmentVExpression.Add(o => o.COUNT_NEXT_SIGN.HasValue && o.COUNT_NEXT_SIGN == 0
                            && o.COUNT_DOCUMENT > 0 && o.COUNT_TYPE_COMPLETE.HasValue && o.COUNT_TYPE_COMPLETE == 0);
                    }
                }

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listEmrTreatmentVExpression.Add(o => o.APP_CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.APP_MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.AVATAR_URL.ToLower().Contains(this.KEY_WORD)
                        || o.BRANCH_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.CARD_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.CURRENT_DEPARTMENT_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.CURRENT_DEPARTMENT_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.DATA_STORE_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.DATA_STORE_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.END_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.FIRST_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.GENDER_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.GENDER_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.GROUP_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.HEIN_CARD_NUMBER.ToLower().Contains(this.KEY_WORD)
                        || o.HEIN_TREATMENT_TYPE_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.ICD_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.ICD_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.ICD_SUB_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.ICD_TEXT.ToLower().Contains(this.KEY_WORD)
                        || o.IN_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.LAST_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.OUT_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.PATIENT_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.PATIENT_TYPE_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.PATIENT_TYPE_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.STORE_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.TREATMENT_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.TREATMENT_END_TYPE_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.TREATMENT_END_TYPE_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.TREATMENT_RESULT_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.TREATMENT_RESULT_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.TREATMENT_TYPE_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.TREATMENT_TYPE_NAME.ToLower().Contains(this.KEY_WORD)
                        || o.VIR_PATIENT_NAME.ToLower().Contains(this.KEY_WORD)
                        );
                }

                search.listEmrTreatmentVExpression.AddRange(listEmrTreatmentVExpression);
                search.OrderField = OrderProcess.GetOrderField<V_EMR_TREATMENT>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listEmrTreatmentExpression.Clear();
                search.listEmrTreatmentExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
