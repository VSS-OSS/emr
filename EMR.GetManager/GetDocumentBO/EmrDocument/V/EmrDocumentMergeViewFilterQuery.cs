using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.GetManager.SqlBO;
using EMR.UTILITY;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;

namespace EMR.GetManager.GetDocumentBO.EmrDocument.V
{
    public class EmrDocumentMergeViewFilterQuery : EmrDocumentMergeViewFilter
    {
        public EmrDocumentMergeViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        internal EmrDocumentSO Query()
        {
            EmrDocumentSO search = new EmrDocumentSO();
            try
            {
                if (this.TREATMENT_ID.HasValue)
                {
                    listExpression.Add(o => o.TREATMENT_ID.HasValue && o.TREATMENT_ID == this.TREATMENT_ID);
                }
                if (this.TREATMENT_IDs != null)
                {
                    listExpression.Add(o => o.TREATMENT_ID.HasValue && this.TREATMENT_IDs.Contains(o.TREATMENT_ID.Value));
                }
                if (this.DOCUMENT_TYPE_ID.HasValue)
                {
                    listExpression.Add(o => o.DOCUMENT_TYPE_ID == this.DOCUMENT_TYPE_ID);
                }

                if (this.HAS_NEXT_SIGNER.HasValue)
                {
                    if (this.HAS_NEXT_SIGNER.Value)
                    {
                        listExpression.Add(o => o.NEXT_SIGNER != null || o.NEXT_FLOW_ID.HasValue);
                    }
                    else
                    {
                        listExpression.Add(o => o.NEXT_SIGNER == null || o.NEXT_FLOW_ID.HasValue);
                    }
                }

                if (this.HAS_REJECTER.HasValue)
                {
                    if (this.HAS_REJECTER.Value)
                    {
                        listExpression.Add(o => o.REJECTER != null);
                    }
                    else
                    {
                        listExpression.Add(o => o.REJECTER == null);
                    }
                }

                if (this.IS_DELETE.HasValue)
                {
                    if (this.IS_DELETE.Value)
                    {
                        listExpression.Add(o => o.IS_DELETE.HasValue && o.IS_DELETE.Value == Constant.IS_TRUE);
                    }
                    else
                    {
                        listExpression.Add(o => !o.IS_DELETE.HasValue || o.IS_DELETE.Value != Constant.IS_TRUE);
                    }
                }

                if (this.HAS_NEXT_SIGNER_OR_NOT_SIGNERS.HasValue)
                {
                    if (this.HAS_NEXT_SIGNER_OR_NOT_SIGNERS.Value)
                    {
                        listExpression.Add(o => o.NEXT_SIGNER != null || o.SIGNERS == null);
                    }
                    else
                    {
                        listExpression.Add(o => o.NEXT_SIGNER == null && o.SIGNERS != null);
                    }
                }

                search.listVEmrDocumentExpression.AddRange(listExpression);
                search.OrderField = OrderProcess.GetOrderField<V_EMR_DOCUMENT>(ORDER_FIELD);
                search.OrderDirection = OrderProcess.GetOrderDirection(ORDER_DIRECTION);
                search.OrderField1 = OrderProcess.GetOrderField<V_EMR_DOCUMENT>(ORDER_FIELD1);
                search.OrderDirection1 = OrderProcess.GetOrderDirection(ORDER_DIRECTION1);
                search.OrderField2 = OrderProcess.GetOrderField<V_EMR_DOCUMENT>(ORDER_FIELD2);
                search.OrderDirection2 = OrderProcess.GetOrderDirection(ORDER_DIRECTION2);
                search.OrderField3 = OrderProcess.GetOrderField<V_EMR_DOCUMENT>(ORDER_FIELD3);
                search.OrderDirection3 = OrderProcess.GetOrderDirection(ORDER_DIRECTION3);
                search.OrderField4 = OrderProcess.GetOrderField<V_EMR_DOCUMENT>(ORDER_FIELD4);
                search.OrderDirection4 = OrderProcess.GetOrderDirection(ORDER_DIRECTION4);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVEmrDocumentExpression.Clear();
                search.listVEmrDocumentExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
