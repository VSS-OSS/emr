using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.UTILITY;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.GetManager.GetPatientBO.EmrPatientCertificate.Ev
{
    public class EmrPatientCertificateFilterQuery : EmrPatientCertificateFilter
    {
        public EmrPatientCertificateFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<EMR_PATIENT_CERTIFICATE, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<EMR_PATIENT_CERTIFICATE, bool>>>();
        internal List<string> listExpressionSql = new List<string>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrPatientCertificateSO Query()
        {
            EmrPatientCertificateSO search = new EmrPatientCertificateSO();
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
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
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
                if (this.IDs != null && this.IDs.Count > 0)
                {
                    listExpression.Add(o => this.IDs.Contains(o.ID));
                }
                #endregion
                if (!String.IsNullOrEmpty(this.PATIENT_CODE))
                {
                    listExpression.Add(o => o.PATIENT_CODE == this.PATIENT_CODE);
                }

                if (!String.IsNullOrEmpty(this.CCCD_NUMBER__EXACT))
                {
                    listExpression.Add(o => o.CCCD_NUMBER == this.CCCD_NUMBER__EXACT);
                }

                search.listEmrPatientCertificateExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<EMR_PATIENT_CERTIFICATE>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listEmrPatientCertificateExpression.Clear();
                search.listEmrPatientCertificateExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
