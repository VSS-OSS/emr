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
    public class EmrDocumentViewFilterQuery : EmrDocumentViewFilter
    {
        public List<long> CURRENT_FLOW_IDS { get; set; }

        public EmrDocumentViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT, bool>>> listExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT, bool>>>();

        internal Inventec.Backend.MANAGER.OrderProcessorBase OrderProcess = new Inventec.Backend.MANAGER.OrderProcessorBase();

        [Obsolete("Chuyen sang dung ToQuery de giam thoi gian truy van")]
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

                if (!String.IsNullOrEmpty(this.NEXT_SIGNER__EXACT))
                {
                    if (this.CURRENT_FLOW_IDS != null)
                    {
                        listExpression.Add(o => (o.NEXT_SIGNER == this.NEXT_SIGNER__EXACT)
                            || (o.NEXT_FLOW_ID.HasValue && this.CURRENT_FLOW_IDS.Contains(o.NEXT_FLOW_ID.Value))
                            || (o.IS_SIGN_PARALLEL.HasValue && o.IS_SIGN_PARALLEL.Value == Constant.IS_TRUE && o.UN_SIGNERS != null && ("," + o.UN_SIGNERS + ",").Contains(("," + this.NEXT_SIGNER__EXACT + ","))));
                    }
                    else
                    {
                        listExpression.Add(o => o.NEXT_SIGNER == this.NEXT_SIGNER__EXACT
                            || (o.IS_SIGN_PARALLEL.HasValue && o.IS_SIGN_PARALLEL.Value == Constant.IS_TRUE && o.UN_SIGNERS != null && ("," + o.UN_SIGNERS + ",").Contains(("," + this.NEXT_SIGNER__EXACT + ","))));
                    }
                    listExpression.Add(o => !o.COUNT_RESIGN_FAILED.HasValue || o.COUNT_RESIGN_FAILED.Value <= 0);
                }

                if (!String.IsNullOrWhiteSpace(this.NEXT_ROOM_CODE__NULL_OR_EXACT))
                {
                    listExpression.Add(o => o.NEXT_ROOM == null || o.NEXT_ROOM == this.NEXT_ROOM_CODE__NULL_OR_EXACT);
                }

                if (!String.IsNullOrEmpty(this.REJECTER__EXACT))
                {
                    listExpression.Add(o => o.REJECTER == this.REJECTER__EXACT);
                }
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
                if (this.DOCUMENT_TYPE_IDs != null)
                {
                    listExpression.Add(o => o.DOCUMENT_TYPE_ID.HasValue && this.DOCUMENT_TYPE_IDs.Contains(o.DOCUMENT_TYPE_ID.Value));
                }

                if (!String.IsNullOrEmpty(this.SIGNERS))
                {
                    this.SIGNERS = string.Format(",{0},", this.SIGNERS.ToUpper());
                    listExpression.Add(o => o.SIGNERS != null && ("," + o.SIGNERS + ",").ToUpper().Contains(this.SIGNERS));
                }

                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToUpper().Trim();
                    listExpression.Add(o => o.DOCUMENT_CODE.ToUpper().Contains(this.KEY_WORD)
                        || o.DOCUMENT_NAME.ToUpper().Contains(this.KEY_WORD)
                        || o.NEXT_SIGNER.ToUpper().Contains(this.KEY_WORD)
                        || o.REJECTER.ToUpper().Contains(this.KEY_WORD)
                        || o.TREATMENT_CODE.ToUpper().Contains(this.KEY_WORD)
                        || o.PATIENT_CODE.ToUpper().Contains(this.KEY_WORD)
                        || o.VIR_PATIENT_NAME.ToUpper().Contains(this.KEY_WORD));
                }

                if (this.IS_REJECTER_NOT_NULL.HasValue)
                {
                    if (this.IS_REJECTER_NOT_NULL.Value)
                    {
                        listExpression.Add(o => o.REJECTER != null);
                    }
                    else
                    {
                        listExpression.Add(o => o.REJECTER == null);
                    }
                }

                if (this.IS_NEXT_SIGNER_NOT_NULL.HasValue)
                {
                    if (this.IS_NEXT_SIGNER_NOT_NULL.Value)
                    {
                        listExpression.Add(o => o.NEXT_SIGNER != null);
                    }
                    else
                    {
                        listExpression.Add(o => o.NEXT_SIGNER == null);
                    }
                }

                if (this.IS_STORE_TIME_NOT_NULL.HasValue)
                {
                    if (this.IS_STORE_TIME_NOT_NULL.Value)
                    {
                        listExpression.Add(o => o.STORE_TIME.HasValue);
                    }
                    else
                    {
                        listExpression.Add(o => !o.STORE_TIME.HasValue);
                    }
                }

                if (this.HAS_NEXT_SIGNER.HasValue)
                {
                    if (this.HAS_NEXT_SIGNER.Value)
                    {
                        listExpression.Add(o => o.NEXT_SIGNER != null || o.NEXT_FLOW_ID.HasValue);
                    }
                    else
                    {
                        listExpression.Add(o => o.NEXT_SIGNER == null && !o.NEXT_FLOW_ID.HasValue);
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

                if (!String.IsNullOrEmpty(this.TREATMENT_CODE__EXACT))
                {
                    listExpression.Add(o => o.TREATMENT_CODE == this.TREATMENT_CODE__EXACT);
                }

                if (!String.IsNullOrEmpty(this.HIS_CODE__EXACT))
                {
                    listExpression.Add(o => o.HIS_CODE == this.HIS_CODE__EXACT);
                }

                if (!String.IsNullOrEmpty(this.DOCUMENT_CODE__EXACT))
                {
                    listExpression.Add(o => o.DOCUMENT_CODE == this.DOCUMENT_CODE__EXACT);
                }

                if (!String.IsNullOrEmpty(this.DOCUMENT_NAME__EXACT))
                {
                    listExpression.Add(o => o.DOCUMENT_NAME == this.DOCUMENT_NAME__EXACT);
                }

                if (!String.IsNullOrEmpty(this.DOCUMENT_TYPE_CODE__EXACT))
                {
                    listExpression.Add(o => o.DOCUMENT_TYPE_CODE == this.DOCUMENT_TYPE_CODE__EXACT);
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
                if (this.HAS_RESIGN_FAILED.HasValue)
                {
                    if (this.HAS_RESIGN_FAILED.Value)
                    {
                        listExpression.Add(o => o.COUNT_RESIGN_FAILED.HasValue && o.COUNT_RESIGN_FAILED.Value > 0);
                    }
                    else
                    {
                        listExpression.Add(o => !o.COUNT_RESIGN_FAILED.HasValue || o.COUNT_RESIGN_FAILED.Value <= 0);
                    }
                }
                if (this.HAS_RESIGN_WAITING.HasValue)
                {
                    if (this.HAS_RESIGN_WAITING.Value)
                    {
                        listExpression.Add(o => o.COUNT_RESIGN_WAIT.HasValue && o.COUNT_RESIGN_WAIT.Value > 0);
                    }
                    else
                    {
                        listExpression.Add(o => !o.COUNT_RESIGN_WAIT.HasValue || o.COUNT_RESIGN_WAIT.Value <= 0);
                    }
                }
                if (this.CREATE_DATE_FROM.HasValue)
                {
                    listExpression.Add(o => o.CREATE_DATE.HasValue && o.CREATE_DATE.Value >= this.CREATE_DATE_FROM.Value);
                }
                if (this.CREATE_DATE_TO.HasValue)
                {
                    listExpression.Add(o => o.CREATE_DATE.HasValue && o.CREATE_DATE.Value <= this.CREATE_DATE_TO.Value);
                }
                if (this.DOCUMENT_DATE_FROM.HasValue)
                {
                    listExpression.Add(o => o.DOCUMENT_DATE.HasValue && o.DOCUMENT_DATE.Value >= this.DOCUMENT_DATE_FROM.Value);
                }
                if (this.DOCUMENT_DATE_TO.HasValue)
                {
                    listExpression.Add(o => o.DOCUMENT_DATE.HasValue && o.DOCUMENT_DATE.Value <= this.DOCUMENT_DATE_TO.Value);
                }

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD_UNSIGN))
                {
                    this.KEY_WORD_UNSIGN = Inventec.Common.String.Convert.UnSignVNese(this.KEY_WORD_UNSIGN.ToLower().Trim());
                    listExpression.Add(o => o.DOCUMENT_NAME_UNSIGN.ToLower().Contains(this.KEY_WORD_UNSIGN)
                        || o.PATIENT_NAME_UNSIGN.ToLower().Contains(this.KEY_WORD_UNSIGN)
                        );
                }

                if (this.HAS_SIGNERS.HasValue)
                {
                    if (this.HAS_SIGNERS.Value)
                    {
                        listExpression.Add(o => o.SIGNERS != null);
                    }
                    else
                    {
                        listExpression.Add(o => o.SIGNERS == null);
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

                if (!String.IsNullOrEmpty(this.DEPENDENT_CODE__EXACT))
                {
                    listExpression.Add(o => o.DEPENDENT_CODE == this.DEPENDENT_CODE__EXACT);
                }

                if (!String.IsNullOrEmpty(this.PARENT_DEPENDENT_CODE__EXACT))
                {
                    listExpression.Add(o => o.PARENT_DEPENDENT_CODE == this.PARENT_DEPENDENT_CODE__EXACT);
                }

                if (this.OUT_TIME__FROM.HasValue)
                {
                    listExpression.Add(o => o.OUT_TIME.HasValue && o.OUT_TIME.Value >= this.OUT_TIME__FROM.Value);
                }
                if (this.OUT_TIME__TO.HasValue)
                {
                    listExpression.Add(o => o.OUT_TIME.HasValue && o.OUT_TIME.Value <= this.OUT_TIME__TO.Value);
                }
                if (this.OUT_DATE__FROM.HasValue)
                {
                    listExpression.Add(o => o.OUT_DATE.HasValue && o.OUT_DATE.Value >= this.OUT_DATE__FROM.Value);
                }
                if (this.OUT_DATE__TO.HasValue)
                {
                    listExpression.Add(o => o.OUT_DATE.HasValue && o.OUT_DATE.Value <= this.OUT_DATE__TO.Value);
                }
                if (this.OUT_DATE__EQUAL.HasValue)
                {
                    listExpression.Add(o => o.OUT_DATE.HasValue && o.OUT_DATE.Value == this.OUT_DATE__EQUAL.Value);
                }

                if (this.IS_PATIENT_ISSUED.HasValue)
                {
                    if (this.IS_PATIENT_ISSUED.Value)
                    {
                        listExpression.Add(o => o.IS_PATIENT_ISSUED == Constant.IS_TRUE);
                    }
                    else
                    {
                        listExpression.Add(o => !o.IS_PATIENT_ISSUED.HasValue || o.IS_PATIENT_ISSUED != Constant.IS_TRUE);
                    }
                }

                if (this.IS_ALLOW_PATIENT_ISSUE.HasValue)
                {
                    if (this.IS_ALLOW_PATIENT_ISSUE.Value)
                    {
                        listExpression.Add(o => o.IS_ALLOW_PATIENT_ISSUE == Constant.IS_TRUE);
                    }
                    else
                    {
                        listExpression.Add(o => !o.IS_ALLOW_PATIENT_ISSUE.HasValue || o.IS_ALLOW_PATIENT_ISSUE != Constant.IS_TRUE);
                    }
                }
                if (this.IS_MEDICAL_PAYMENT_EVIDENCE.HasValue)
                {
                    if (this.IS_MEDICAL_PAYMENT_EVIDENCE.Value)
                    {
                        listExpression.Add(o => o.IS_MEDICAL_PAYMENT_EVIDENCE == Constant.IS_TRUE);
                    }
                    else
                    {
                        listExpression.Add(o => !o.IS_MEDICAL_PAYMENT_EVIDENCE.HasValue || o.IS_MEDICAL_PAYMENT_EVIDENCE != Constant.IS_TRUE);
                    }
                }
                if (!string.IsNullOrWhiteSpace(this.PATIENT_CODE__EXACT))
                {
                    listExpression.Add(o => o.PATIENT_CODE == this.PATIENT_CODE__EXACT);
                }
                if (!string.IsNullOrWhiteSpace(this.VIR_PATIENT_NAME))
                {
                    listExpression.Add(o => o.VIR_PATIENT_NAME != null && o.VIR_PATIENT_NAME.ToLower().Contains(this.VIR_PATIENT_NAME)
                        || o.VIR_PATIENT_NAME.ToLower().Contains(this.VIR_PATIENT_NAME)
                        );
                }
                if (this.OUT_MONTH__EQUAL.HasValue)
                {
                    listExpression.Add(o => o.VIR_OUT_MONTH.HasValue && o.VIR_OUT_MONTH.Value == this.OUT_MONTH__EQUAL.Value);
                }
                if (this.OUT_YEAR__EQUAL.HasValue)
                {
                    listExpression.Add(o => o.VIR_OUT_YEAR.HasValue && o.VIR_OUT_YEAR.Value == this.OUT_YEAR__EQUAL.Value);
                }
                if (this.CREATE_MONTH__EQUAL.HasValue)
                {
                    listExpression.Add(o => o.VIR_CREATE_MONTH.HasValue && o.VIR_CREATE_MONTH.Value == this.CREATE_MONTH__EQUAL.Value);
                }
                if (this.CREATE_YEAR__EQUAL.HasValue)
                {
                    listExpression.Add(o => o.VIR_CREATE_YEAR.HasValue && o.VIR_CREATE_YEAR.Value == this.CREATE_YEAR__EQUAL.Value);
                }
                if (this.CREATE_DATE__EQUAL.HasValue)
                {
                    listExpression.Add(o => o.CREATE_DATE.HasValue && o.CREATE_DATE.Value == this.CREATE_DATE__EQUAL.Value);
                }
                if (!string.IsNullOrWhiteSpace(this.CANCEL_LOGINNAME__EXACT))
                {
                    listExpression.Add(o => o.CANCEL_LOGINNAME == this.CANCEL_LOGINNAME__EXACT);
                }

                if (this.CURRENT_DEPARTMENT_CODEs != null)
                {
                    listExpression.Add(o => o.CURRENT_DEPARTMENT_CODE != null && this.CURRENT_DEPARTMENT_CODEs.Contains(o.CURRENT_DEPARTMENT_CODE));
                }
                if (this.TREATMENT_CODEs != null)
                {
                    listExpression.Add(o => o.TREATMENT_CODE != null && this.TREATMENT_CODEs.Contains(o.TREATMENT_CODE));
                }
                if (this.EXP_MEDI_STOCK_CODEs != null)
                {
                    listExpression.Add(o => o.EXP_MEDI_STOCK_CODE != null && this.EXP_MEDI_STOCK_CODEs.Contains(o.EXP_MEDI_STOCK_CODE));
                }
                if (this.IMP_MEDI_STOCK_CODEs != null)
                {
                    listExpression.Add(o => o.IMP_MEDI_STOCK_CODE != null && this.IMP_MEDI_STOCK_CODEs.Contains(o.IMP_MEDI_STOCK_CODE));
                }
                if (this.REQ_DEPARTMENT_CODEs != null)
                {
                    listExpression.Add(o => o.REQ_DEPARTMENT_CODE != null && this.REQ_DEPARTMENT_CODEs.Contains(o.REQ_DEPARTMENT_CODE));
                }
                if (!String.IsNullOrEmpty(this.EXP_MEST_CODE__EXACT))
                {
                    listExpression.Add(o => o.EXP_MEST_CODE == this.EXP_MEST_CODE__EXACT);
                }
                if (!String.IsNullOrEmpty(this.IMP_MEST_CODE__EXACT))
                {
                    listExpression.Add(o => o.IMP_MEST_CODE == this.IMP_MEST_CODE__EXACT);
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

        /// <summary>
        /// Điều kiện lọc theo trạng thái lưu trữ của bệnh án, dùng chung cho EmrDocument/GetView
        /// (cả nhánh thường lẫn nhánh NEXT_SIGNER__EXACT) và EmrDocument/GetCount.
        ///
        /// Bệnh án đã lưu trữ (STORE_TIME IS NOT NULL) vẫn được coi là "chưa lưu trữ" đối với loại văn bản
        /// cho phép tạo/sửa/ký khi bệnh án đã lưu trữ (EMR_DOCUMENT_TYPE.IS_ALLOW_EDIT_WHEN_STORED = 1),
        /// đồng bộ với nghiệp vụ ký EmrTreatmentCheckVerifyHasStoreWithKeyConfig.
        ///
        /// Chỉ ghép tên cột và literal "1" cố định -> không có nguy cơ SQL injection.
        /// </summary>
        /// <param name="storeTimeCol">Cột STORE_TIME, vd "STORE_TIME" hoặc "D.STORE_TIME"</param>
        /// <param name="docTypeCol">Cột DOCUMENT_TYPE_ID, vd "DOCUMENT_TYPE_ID" hoặc "D.DOCUMENT_TYPE_ID"</param>
        /// <param name="stored">true: lấy văn bản của bệnh án đã lưu trữ (và loại KHÔNG được ngoại lệ);
        /// false: lấy văn bản của bệnh án chưa lưu trữ hoặc loại được ngoại lệ</param>
        internal static string BuildStoreTimeCondition(string storeTimeCol, string docTypeCol, bool stored)
        {
            string allowEditWhenStored = "EXISTS (SELECT 1 FROM EMR_DOCUMENT_TYPE DT WHERE DT.ID = " + docTypeCol
                + " AND DT.IS_ALLOW_EDIT_WHEN_STORED = 1)";
            return stored
                ? "(" + storeTimeCol + " IS NOT NULL AND NOT " + allowEditWhenStored + ")"
                : "(" + storeTimeCol + " IS NULL OR " + allowEditWhenStored + ")";
        }

        internal EMR.DAO.Sql.SqlBuildResult ToQueryBuild()
        {
            var r = new EMR.DAO.Sql.SqlBuildResult();

            try
            {
                EMR.DAO.Sql.SqlDAO sqlHelper= new EMR.DAO.Sql.SqlDAO();

                #region Abstract Base

                if (this.ID.HasValue)
                    sqlHelper.AddParam(r, "ID = :ID", "ID", this.ID.Value);

                if (this.IS_ACTIVE.HasValue)
                    sqlHelper.AddParam(r, "IS_ACTIVE = :IS_ACTIVE", "IS_ACTIVE", this.IS_ACTIVE.Value);

                if (this.CREATE_TIME_FROM.HasValue)
                    sqlHelper.AddParam(r, "CREATE_TIME >= :CT_FROM", "CT_FROM", this.CREATE_TIME_FROM.Value);

                if (this.CREATE_TIME_FROM__GREATER.HasValue)
                    sqlHelper.AddParam(r, "CREATE_TIME > :CT_FROM_GT", "CT_FROM_GT", this.CREATE_TIME_FROM__GREATER.Value);

                if (this.CREATE_TIME_TO.HasValue)
                    sqlHelper.AddParam(r, "CREATE_TIME <= :CT_TO", "CT_TO", this.CREATE_TIME_TO.Value);

                if (this.CREATE_TIME_TO__LESS.HasValue)
                    sqlHelper.AddParam(r, "CREATE_TIME < :CT_TO_LT", "CT_TO_LT", this.CREATE_TIME_TO__LESS.Value);

                if (this.MODIFY_TIME_FROM.HasValue)
                    sqlHelper.AddParam(r, "MODIFY_TIME >= :MT_FROM", "MT_FROM", this.MODIFY_TIME_FROM.Value);

                if (this.MODIFY_TIME_FROM__GREATER.HasValue)
                    sqlHelper.AddParam(r, "MODIFY_TIME > :MT_FROM_GT", "MT_FROM_GT", this.MODIFY_TIME_FROM__GREATER.Value);

                if (this.MODIFY_TIME_TO.HasValue)
                    sqlHelper.AddParam(r, "MODIFY_TIME <= :MT_TO", "MT_TO", this.MODIFY_TIME_TO.Value);

                if (this.MODIFY_TIME_TO__LESS.HasValue)
                    sqlHelper.AddParam(r, "MODIFY_TIME < :MT_TO_LT", "MT_TO_LT", this.MODIFY_TIME_TO__LESS.Value);

                if (!string.IsNullOrEmpty(this.CREATOR))
                    sqlHelper.AddParam(r, "CREATOR = :CREATOR", "CREATOR", this.CREATOR);

                if (!string.IsNullOrEmpty(this.MODIFIER))
                    sqlHelper.AddParam(r, "MODIFIER = :MODIFIER", "MODIFIER", this.MODIFIER);

                if (!string.IsNullOrEmpty(this.GROUP_CODE))
                    sqlHelper.AddParam(r, "GROUP_CODE = :GROUP_CODE", "GROUP_CODE", this.GROUP_CODE);

                #endregion

                #region IN CLAUSE

                if (this.IDs != null)
                    sqlHelper.BuildInClause(r, "ID", "ID_IN", this.IDs, -1L);

                if (this.TREATMENT_IDs != null)
                    sqlHelper.BuildInClause(r, "TREATMENT_ID", "TRT_IN", this.TREATMENT_IDs, -1L);

                if (this.DOCUMENT_TYPE_IDs != null)
                    sqlHelper.BuildInClause(r, "DOCUMENT_TYPE_ID", "DOC_TYPE_IN", this.DOCUMENT_TYPE_IDs, -1L);

                if (this.CURRENT_DEPARTMENT_CODEs != null)
                    sqlHelper.BuildInClause(r, "CURRENT_DEPARTMENT_CODE", "CURRENT_DEPARTMENT_CODEs", this.CURRENT_DEPARTMENT_CODEs, "__DUMMY__");

                if (this.TREATMENT_CODEs != null)
                    sqlHelper.BuildInClause(r, "TREATMENT_CODE", "TREATMENT_CODEs", this.TREATMENT_CODEs, "__DUMMY__");

                if (this.EXP_MEDI_STOCK_CODEs != null)
                    sqlHelper.BuildInClause(r, "EXP_MEDI_STOCK_CODE", "EXP_STOCKs", this.EXP_MEDI_STOCK_CODEs, "__DUMMY__");

                if (this.IMP_MEDI_STOCK_CODEs != null)
                    sqlHelper.BuildInClause(r, "IMP_MEDI_STOCK_CODE", "IMP_STOCKs", this.IMP_MEDI_STOCK_CODEs, "__DUMMY__");

                if (this.REQ_DEPARTMENT_CODEs != null)
                    sqlHelper.BuildInClause(r, "REQ_DEPARTMENT_CODE", "REQ_DEPTs", this.REQ_DEPARTMENT_CODEs, "__DUMMY__");

                #endregion

                #region FLAGS

                // Khi có NEXT_SIGNER__EXACT, các ?i?u ki?n IS_REJECTER_NOT_NULL, IS_STORE_TIME_NOT_NULL, IS_DELETE
                // s? ???c x? lý trong EmrDocumentGetViewBehaviorFilterQuery.cs
                if (string.IsNullOrEmpty(this.NEXT_SIGNER__EXACT))
                {
                    if (this.IS_REJECTER_NOT_NULL.HasValue)
                        r.Conditions.Add(this.IS_REJECTER_NOT_NULL.Value ? "REJECTER IS NOT NULL" : "REJECTER IS NULL");

                    // TK-339 (BV Bạch Mai): loại văn bản có IS_ALLOW_EDIT_WHEN_STORED = 1 được tạo/sửa/ký khi
                    // bệnh án đã lưu trữ, nên phải HIỆN ở mọi danh sách lọc theo lưu trữ (tab Đã ký, Từ chối ký
                    // của Văn bản tôi ký, Danh sách văn bản của người tạo...), không chỉ tab Chờ ký.
                    // Dùng chung điều kiện với nhánh NEXT_SIGNER__EXACT và EmrDocument/GetCount.
                    if (this.IS_STORE_TIME_NOT_NULL.HasValue)
                        r.Conditions.Add(BuildStoreTimeCondition("STORE_TIME", "DOCUMENT_TYPE_ID", this.IS_STORE_TIME_NOT_NULL.Value));

                    if (this.IS_DELETE.HasValue)
                        r.Conditions.Add(this.IS_DELETE.Value
                            ? "IS_DELETE = 1"
                            : "(IS_DELETE IS NULL OR IS_DELETE <> 1)");
                }

                if (this.IS_NEXT_SIGNER_NOT_NULL.HasValue)
                    r.Conditions.Add(this.IS_NEXT_SIGNER_NOT_NULL.Value ? "NEXT_SIGNER IS NOT NULL" : "NEXT_SIGNER IS NULL");

                if (this.HAS_NEXT_SIGNER.HasValue)
                    r.Conditions.Add(this.HAS_NEXT_SIGNER.Value
                        ? "(NEXT_SIGNER IS NOT NULL OR NEXT_FLOW_ID IS NOT NULL)"
                        : "(NEXT_SIGNER IS NULL AND NEXT_FLOW_ID IS NULL)");

                if (this.HAS_SIGNERS.HasValue)
                    r.Conditions.Add(this.HAS_SIGNERS.Value ? "SIGNERS IS NOT NULL" : "SIGNERS IS NULL");

                if (this.HAS_NEXT_SIGNER_OR_NOT_SIGNERS.HasValue)
                    r.Conditions.Add(this.HAS_NEXT_SIGNER_OR_NOT_SIGNERS.Value ? "(NEXT_SIGNER IS NOT NULL OR SIGNERS IS NULL)" : "(NEXT_SIGNER IS NULL AND SIGNERS IS NOT NULL)");

                if (this.IS_PATIENT_ISSUED.HasValue)
                    r.Conditions.Add(this.IS_PATIENT_ISSUED.Value ? "IS_PATIENT_ISSUED = 1" : "(IS_PATIENT_ISSUED IS NULL OR IS_PATIENT_ISSUED <> 1)");

                if (this.IS_ALLOW_PATIENT_ISSUE.HasValue)
                    r.Conditions.Add(this.IS_ALLOW_PATIENT_ISSUE.Value ? "IS_ALLOW_PATIENT_ISSUE = 1" : "(IS_ALLOW_PATIENT_ISSUE IS NULL OR IS_ALLOW_PATIENT_ISSUE <> 1)");

                if (this.IS_MEDICAL_PAYMENT_EVIDENCE.HasValue)
                    r.Conditions.Add(this.IS_MEDICAL_PAYMENT_EVIDENCE.Value ? "IS_MEDICAL_PAYMENT_EVIDENCE = 1" : "(IS_MEDICAL_PAYMENT_EVIDENCE IS NULL OR IS_MEDICAL_PAYMENT_EVIDENCE <> 1)");

                if (this.IS_OUTSIDE_TREATMENT.HasValue)
                    r.Conditions.Add(this.IS_OUTSIDE_TREATMENT.Value ? "IS_OUTSIDE_TREATMENT IS NOT NULL AND IS_OUTSIDE_TREATMENT = 1" : "(IS_OUTSIDE_TREATMENT IS NULL OR IS_OUTSIDE_TREATMENT <> 1)");

                if (this.HAS_REJECTER.HasValue)
                    r.Conditions.Add(this.HAS_REJECTER.Value ? "REJECTER IS NOT NULL" : "REJECTER IS NULL");

                if (this.HAS_HEADER_URL.HasValue)
                    r.Conditions.Add(this.HAS_HEADER_URL.Value ? "HEADER_URL IS NOT NULL" : "HEADER_URL IS NULL");

                if (this.HAS_RESIGN_FAILED.HasValue)
                    r.Conditions.Add(this.HAS_RESIGN_FAILED.Value ? "(COUNT_RESIGN_FAILED > 0)" : "(COUNT_RESIGN_FAILED IS NULL OR COUNT_RESIGN_FAILED <= 0)");

                if (this.HAS_RESIGN_WAITING.HasValue)
                    r.Conditions.Add(this.HAS_RESIGN_WAITING.Value ? "(COUNT_RESIGN_WAIT > 0)" : "(COUNT_RESIGN_WAIT IS NULL OR COUNT_RESIGN_WAIT <= 0)");

                #endregion

                #region VALUE

                if (this.OUT_TIME__FROM.HasValue)
                    sqlHelper.AddParam(r, "OUT_TIME >= :OUT_TIME__FROM", "OUT_TIME__FROM", this.OUT_TIME__FROM.Value);

                if (this.OUT_TIME__TO.HasValue)
                    sqlHelper.AddParam(r, "OUT_TIME <= :OUT_TIME__TO", "OUT_TIME__TO", this.OUT_TIME__TO.Value);

                if (this.OUT_DATE__FROM.HasValue)
                    sqlHelper.AddParam(r, "OUT_DATE >= :OUT_DATE__FROM", "OUT_DATE__FROM", this.OUT_DATE__FROM.Value);

                if (this.OUT_DATE__TO.HasValue)
                    sqlHelper.AddParam(r, "OUT_DATE <= :OUT_DATE__TO", "OUT_DATE__TO", this.OUT_DATE__TO.Value);

                if (this.OUT_DATE__EQUAL.HasValue)
                    sqlHelper.AddParam(r, "OUT_DATE = :OUT_DATE__EQUAL", "OUT_DATE__EQUAL", this.OUT_DATE__EQUAL.Value);

                if (this.OUT_MONTH__EQUAL.HasValue)
                    sqlHelper.AddParam(r, "VIR_OUT_MONTH = :OUT_MONTH__EQUAL", "OUT_MONTH__EQUAL", this.OUT_MONTH__EQUAL.Value);

                if (this.OUT_YEAR__EQUAL.HasValue)
                    sqlHelper.AddParam(r, "VIR_OUT_YEAR = :OUT_YEAR__EQUAL", "OUT_YEAR__EQUAL", this.OUT_YEAR__EQUAL.Value);

                if (this.CREATE_MONTH__EQUAL.HasValue)
                    sqlHelper.AddParam(r, "VIR_CREATE_MONTH = :CREATE_MONTH__EQUAL", "CREATE_MONTH__EQUAL", this.CREATE_MONTH__EQUAL.Value);

                if (this.CREATE_YEAR__EQUAL.HasValue)
                    sqlHelper.AddParam(r, "VIR_CREATE_YEAR = :CREATE_YEAR__EQUAL", "CREATE_YEAR__EQUAL", this.CREATE_YEAR__EQUAL.Value);

                if (this.CREATE_DATE__EQUAL.HasValue)
                    sqlHelper.AddParam(r, "CREATE_DATE = :CREATE_DATE__EQUAL", "CREATE_DATE__EQUAL", this.CREATE_DATE__EQUAL.Value);

                if (this.TREATMENT_ID.HasValue)
                    sqlHelper.AddParam(r, "TREATMENT_ID = :TREATMENT_ID", "TREATMENT_ID", this.TREATMENT_ID.Value);

                if (this.DOCUMENT_TYPE_ID.HasValue)
                    sqlHelper.AddParam(r, "DOCUMENT_TYPE_ID = :DOCUMENT_TYPE_ID", "DOCUMENT_TYPE_ID", this.DOCUMENT_TYPE_ID.Value);

                if (!String.IsNullOrWhiteSpace(this.NEXT_ROOM_CODE__NULL_OR_EXACT))
                    sqlHelper.AddParam(r, "(NEXT_ROOM IS NULL OR NEXT_ROOM = :NEXT_ROOM_CODE__NULL_OR_EXACT)", "NEXT_ROOM_CODE__NULL_OR_EXACT", this.NEXT_ROOM_CODE__NULL_OR_EXACT);

                if (this.CREATE_DATE_FROM.HasValue)
                    sqlHelper.AddParam(r, "CREATE_DATE >= :CREATE_DATE_FROM", "CREATE_DATE_FROM", this.CREATE_DATE_FROM.Value);

                if (this.CREATE_DATE_TO.HasValue)
                    sqlHelper.AddParam(r, "CREATE_DATE <= :CREATE_DATE_TO", "CREATE_DATE_TO", this.CREATE_DATE_TO.Value);

                if (this.DOCUMENT_DATE_FROM.HasValue)
                    sqlHelper.AddParam(r, "DOCUMENT_DATE >= :DOCUMENT_DATE_FROM", "DOCUMENT_DATE_FROM", this.DOCUMENT_DATE_FROM.Value);

                if (this.DOCUMENT_DATE_TO.HasValue)
                    sqlHelper.AddParam(r, "DOCUMENT_DATE <= :DOCUMENT_DATE_TO", "DOCUMENT_DATE_TO", this.DOCUMENT_DATE_TO.Value);

                #endregion

                #region EXACT STRING

                sqlHelper.AddExact(r, "TREATMENT_CODE", this.TREATMENT_CODE__EXACT);
                sqlHelper.AddExact(r, "HIS_CODE", this.HIS_CODE__EXACT);
                sqlHelper.AddExact(r, "DOCUMENT_CODE", this.DOCUMENT_CODE__EXACT);
                sqlHelper.AddExact(r, "DOCUMENT_NAME", this.DOCUMENT_NAME__EXACT);
                sqlHelper.AddExact(r, "DOCUMENT_TYPE_CODE", this.DOCUMENT_TYPE_CODE__EXACT);
                sqlHelper.AddExact(r, "MERGE_CODE", this.MERGE_CODE__EXACT);
                sqlHelper.AddExact(r, "PATIENT_CODE", this.PATIENT_CODE__EXACT);
                sqlHelper.AddExact(r, "CANCEL_LOGINNAME", this.CANCEL_LOGINNAME__EXACT);
                sqlHelper.AddExact(r, "DEPENDENT_CODE", this.DEPENDENT_CODE__EXACT);
                sqlHelper.AddExact(r, "PARENT_DEPENDENT_CODE", this.PARENT_DEPENDENT_CODE__EXACT);
                sqlHelper.AddExact(r, "REJECTER", this.REJECTER__EXACT);
                sqlHelper.AddExact(r, "EXP_MEST_CODE", this.EXP_MEST_CODE__EXACT);
                sqlHelper.AddExact(r, "IMP_MEST_CODE", this.IMP_MEST_CODE__EXACT);

                #endregion

                #region SIGNERS FILTER
                if (!string.IsNullOrEmpty(this.SIGNERS))
                {
                    var signerParam = "," + this.SIGNERS.ToLower() + ",";
                    var signerUser = this.SIGNERS.Replace(",", "");

                    r.Conditions.Add(@"INSTR(',' || LOWER(SIGNERS) || ',', :SIGNERS_FILTER) > 0
                        AND (
                            EXISTS (
                                SELECT 1 FROM EMR_SIGN S
                                WHERE S.DOCUMENT_ID = D.ID
                                  AND S.IS_SIGNING IS NULL
                                  AND S.LOGINNAME   = :SIGNERS_USER1
                            )
                            OR EXISTS (
                                SELECT 1 FROM EMR_SIGN S
                                JOIN EMR_SIGN_FLOW_USER F
                                  ON F.SIGN_ID   = S.ID
                                 AND F.IS_ACTIVE = 1
                                 AND F.LOGINNAME = :SIGNERS_USER2
                                WHERE S.DOCUMENT_ID = D.ID
                                  AND S.IS_SIGNING IS NULL
                            )
                        )");

                    r.Parameters["SIGNERS_FILTER"] = signerParam;
                    r.Parameters["SIGNERS_USER1"] = signerUser;
                    r.Parameters["SIGNERS_USER2"] = signerUser;
                }

                if (!string.IsNullOrEmpty(this.UNSIGNED))
                {
                    // Tìm v?n b?n mà loginname CH?A n?m trong danh sách SIGNERS
                    var unsignedParam = "," + this.UNSIGNED.ToLower() + ",";
                    r.Conditions.Add("(SIGNERS IS NULL OR LOWER(',' || SIGNERS || ',') NOT LIKE '%' || :UNSIGNED_FILTER || '%')");
                    r.Parameters["UNSIGNED_FILTER"] = unsignedParam;
                }

                #endregion

                #region KEY WORD

                if (!string.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    sqlHelper.AddKeywordOr(r, "KW", this.KEY_WORD,
                        "DOCUMENT_CODE", "DOCUMENT_NAME", "NEXT_SIGNER", "REJECTER", "TREATMENT_CODE", "PATIENT_CODE", "VIR_PATIENT_NAME");
                }

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD_UNSIGN))
                {
                    string keyWordUnsign = Inventec.Common.String.Convert.UnSignVNese(this.KEY_WORD_UNSIGN.ToLower().Trim());
                    sqlHelper.AddKeywordOr(r, "KW_UNSIGN", keyWordUnsign,
                        "DOCUMENT_NAME_UNSIGN", "PATIENT_NAME_UNSIGN", "PATIENT_CODE", "TREATMENT_CODE");
                }

                if (!string.IsNullOrWhiteSpace(this.VIR_PATIENT_NAME))
                {
                    string patientName = this.VIR_PATIENT_NAME.ToLower().Trim();
                    string nameUnsign = Inventec.Common.String.Convert.UnSignVNese(patientName);
                    // Cùng cột VIR_PATIENT_NAME nhưng 2 keyword khác nhau -> 2 bind param riêng, ghép OR.
                    List<string> keyWord = new List<string>();
                    keyWord.Add(sqlHelper.LikeTerm(r, "VIR_PATIENT_NAME", "PN", patientName));
                    keyWord.Add(sqlHelper.LikeTerm(r, "VIR_PATIENT_NAME", "PN_UNSIGN", nameUnsign));
                    r.Conditions.Add(string.Format("({0})", string.Join(" OR ", keyWord)));
                }

                #endregion
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                r.Conditions.Clear();
                r.Conditions.Add("1=0"); // Luôn luôn sai ?? không l?y d? li?u
            }

            return r;
        }

        /// <summary>
        /// Filter có ÍT NHẤT 1 điều kiện thu hẹp được tập dữ liệu hay không -> dùng để chặn gọi GetView
        /// không có điều kiện lọc (việc 55610). KHÔNG dựa được vào ToQueryBuild().Conditions vì các cờ
        /// IS_*/HAS_* cũng sinh điều kiện nhưng khớp gần như toàn bộ V_EMR_DOCUMENT, vd {"IS_DELETE":false}
        /// -> "(IS_DELETE IS NULL OR IS_DELETE &lt;&gt; 1)" vẫn lọt qua check cũ và quét cả bảng.
        ///
        /// KHÔNG tính là điều kiện lọc: ORDER_FIELD*, ColumnParams, IS_ACTIVE, GROUP_CODE, mọi cờ IS_*/HAS_*,
        /// UNSIGNED (NOT LIKE) và NEXT_ROOM_CODE__NULL_OR_EXACT (NEXT_ROOM IS NULL OR ...).
        /// Thêm trường lọc mới vào ToQueryBuild thì PHẢI bổ sung vào đây, nếu không gọi chỉ với trường đó
        /// sẽ bị chặn (trả rỗng).
        /// </summary>
        internal bool HasFilterCondition()
        {
            return this.ID.HasValue
                || this.CREATE_TIME_FROM.HasValue || this.CREATE_TIME_FROM__GREATER.HasValue
                || this.CREATE_TIME_TO.HasValue || this.CREATE_TIME_TO__LESS.HasValue
                || this.MODIFY_TIME_FROM.HasValue || this.MODIFY_TIME_FROM__GREATER.HasValue
                || this.MODIFY_TIME_TO.HasValue || this.MODIFY_TIME_TO__LESS.HasValue
                || !string.IsNullOrWhiteSpace(this.CREATOR)
                || !string.IsNullOrWhiteSpace(this.MODIFIER)

                // IN: list rỗng vẫn tính vì ToQueryBuild sinh "1 = -1" -> trả rỗng, không quét bảng
                || this.IDs != null
                || this.TREATMENT_IDs != null
                || this.DOCUMENT_TYPE_IDs != null
                || this.CURRENT_DEPARTMENT_CODEs != null
                || this.TREATMENT_CODEs != null
                || this.EXP_MEDI_STOCK_CODEs != null
                || this.IMP_MEDI_STOCK_CODEs != null
                || this.REQ_DEPARTMENT_CODEs != null

                || this.TREATMENT_ID.HasValue
                || this.DOCUMENT_TYPE_ID.HasValue
                || this.CREATE_DATE_FROM.HasValue || this.CREATE_DATE_TO.HasValue || this.CREATE_DATE__EQUAL.HasValue
                || this.CREATE_MONTH__EQUAL.HasValue || this.CREATE_YEAR__EQUAL.HasValue
                || this.DOCUMENT_DATE_FROM.HasValue || this.DOCUMENT_DATE_TO.HasValue
                || this.OUT_TIME__FROM.HasValue || this.OUT_TIME__TO.HasValue
                || this.OUT_DATE__FROM.HasValue || this.OUT_DATE__TO.HasValue || this.OUT_DATE__EQUAL.HasValue
                || this.OUT_MONTH__EQUAL.HasValue || this.OUT_YEAR__EQUAL.HasValue

                || !string.IsNullOrWhiteSpace(this.TREATMENT_CODE__EXACT)
                || !string.IsNullOrWhiteSpace(this.HIS_CODE__EXACT)
                || !string.IsNullOrWhiteSpace(this.DOCUMENT_CODE__EXACT)
                || !string.IsNullOrWhiteSpace(this.DOCUMENT_NAME__EXACT)
                || !string.IsNullOrWhiteSpace(this.DOCUMENT_TYPE_CODE__EXACT)
                || !string.IsNullOrWhiteSpace(this.MERGE_CODE__EXACT)
                || !string.IsNullOrWhiteSpace(this.PATIENT_CODE__EXACT)
                || !string.IsNullOrWhiteSpace(this.CANCEL_LOGINNAME__EXACT)
                || !string.IsNullOrWhiteSpace(this.DEPENDENT_CODE__EXACT)
                || !string.IsNullOrWhiteSpace(this.PARENT_DEPENDENT_CODE__EXACT)
                || !string.IsNullOrWhiteSpace(this.REJECTER__EXACT)
                || !string.IsNullOrWhiteSpace(this.EXP_MEST_CODE__EXACT)
                || !string.IsNullOrWhiteSpace(this.IMP_MEST_CODE__EXACT)

                || !string.IsNullOrWhiteSpace(this.SIGNERS)
                || !string.IsNullOrWhiteSpace(this.KEY_WORD)
                || !string.IsNullOrWhiteSpace(this.KEY_WORD_UNSIGN)
                || !string.IsNullOrWhiteSpace(this.VIR_PATIENT_NAME)

                // Không nằm trong ToQueryBuild: behavior pre-fetch danh sách ID văn bản chờ ký theo user
                || !string.IsNullOrWhiteSpace(this.NEXT_SIGNER__EXACT);
        }
    }
}
