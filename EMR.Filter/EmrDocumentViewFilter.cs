
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrDocumentViewFilter : FilterBase
    {
        public string ORDER_FIELD1 { get; set; }
        public string ORDER_DIRECTION1 { get; set; }

        public string ORDER_FIELD2 { get; set; }
        public string ORDER_DIRECTION2 { get; set; }

        public string ORDER_FIELD3 { get; set; }
        public string ORDER_DIRECTION3 { get; set; }

        public string ORDER_FIELD4 { get; set; }
        public string ORDER_DIRECTION4 { get; set; }

        public string REJECTER__EXACT { get; set; }
        public string NEXT_SIGNER__EXACT { get; set; }
        public string SIGNERS { get; set; }
        public string CANCEL_LOGINNAME__EXACT { get; set; }
        public string UNSIGNED { get; set; }

        public bool? IS_REJECTER_NOT_NULL { get; set; }
        public bool? IS_NEXT_SIGNER_NOT_NULL { get; set; }
        public bool? IS_STORE_TIME_NOT_NULL { get; set; }

        public long? TREATMENT_ID { get; set; }
        public long? DOCUMENT_TYPE_ID { get; set; }

        public List<long> TREATMENT_IDs { get; set; }
        public List<string> TREATMENT_CODEs { get; set; }
        public List<long> DOCUMENT_TYPE_IDs { get; set; }
        public List<string> CURRENT_DEPARTMENT_CODEs { get; set; }

        /// <summary>
        /// Loc theo kho xuat tren phieu (chon nhieu)
        /// </summary>
        public List<string> EXP_MEDI_STOCK_CODEs { get; set; }
        /// <summary>
        /// Loc theo kho nhap tren phieu (chon nhieu)
        /// </summary>
        public List<string> IMP_MEDI_STOCK_CODEs { get; set; }
        /// <summary>
        /// Loc theo khoa yeu cau tren phieu (chon nhieu)
        /// </summary>
        public List<string> REQ_DEPARTMENT_CODEs { get; set; }

        public string DOCUMENT_CODE__EXACT { get; set; }
        public string DOCUMENT_NAME__EXACT { get; set; }
        public string TREATMENT_CODE__EXACT { get; set; }
        public string HIS_CODE__EXACT { get; set; }
        public string DOCUMENT_TYPE_CODE__EXACT { get; set; }
        public string MERGE_CODE__EXACT { get; set; }
        public string PATIENT_CODE__EXACT { get; set; }
        public string VIR_PATIENT_NAME { get; set; }
        /// <summary>
        /// Loc theo ma phieu xuat kho (so sanh bang)
        /// </summary>
        public string EXP_MEST_CODE__EXACT { get; set; }
        /// <summary>
        /// Loc theo ma phieu nhap kho (so sanh bang)
        /// </summary>
        public string IMP_MEST_CODE__EXACT { get; set; }

        public bool? HAS_NEXT_SIGNER { get; set; }
        public bool? HAS_REJECTER { get; set; }
        public bool? HAS_SIGNERS { get; set; }
        public bool? HAS_NEXT_SIGNER_OR_NOT_SIGNERS { get; set; }

        public bool? IS_DELETE { get; set; }

        public string NEXT_ROOM_CODE__NULL_OR_EXACT { get; set; }

        public bool? HAS_HEADER_URL { get; set; }

        public bool? HAS_RESIGN_FAILED { get; set; }
        public bool? HAS_RESIGN_WAITING { get; set; }

        /// <summary>
        /// Ngay tao (tu)
        /// </summary>
        public long? CREATE_DATE_FROM { get; set; }
        /// <summary>
        /// Ngay tao (den)
        /// </summary>
        public long? CREATE_DATE_TO { get; set; }

        public long? DOCUMENT_DATE_FROM { get; set; }
        public long? DOCUMENT_DATE_TO { get; set; }

        public string KEY_WORD_UNSIGN { get; set; }

        public string DEPENDENT_CODE__EXACT { get; set; }
        public string PARENT_DEPENDENT_CODE__EXACT { get; set; }

        public long? OUT_TIME__FROM { get; set; }
        public long? OUT_TIME__TO { get; set; }
        public long? OUT_DATE__FROM { get; set; }
        public long? OUT_DATE__TO { get; set; }
        public long? OUT_DATE__EQUAL { get; set; }

        public bool? IS_PATIENT_ISSUED { get; set; }
        public bool? IS_ALLOW_PATIENT_ISSUE { get; set; }
        public bool? IS_MEDICAL_PAYMENT_EVIDENCE { get; set; }

        public long? OUT_YEAR__EQUAL { get; set; }
        public long? OUT_MONTH__EQUAL { get; set; }
        public long? CREATE_YEAR__EQUAL { get; set; }
        public long? CREATE_MONTH__EQUAL { get; set; }
        public long? CREATE_DATE__EQUAL { get; set; }
        public bool? IS_OUTSIDE_TREATMENT { get; set; }

        public EmrDocumentViewFilter()
            : base()
        {
        }
    }
}
