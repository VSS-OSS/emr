using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetDocumentBO.EmrDocument.V
{
    class EmrDocumentViewDTO
    {
        public string APP_CREATOR { get; set; }
        public string APP_MODIFIER { get; set; }
        public string APPROVAL_SIGN_LOGINNAME { get; set; }
        public string APPROVAL_SIGN_TITLE { get; set; }
        public string APPROVAL_SIGN_USERNAME { get; set; }
        public long? APPROVAL_SIGNER_ID { get; set; }
        public long? ATTACHMENT_COUNT { get; set; }
        public string CANCEL_LOGINNAME { get; set; }
        public string CANCEL_REASON { get; set; }
        public string CANCEL_USERNAME { get; set; }
        public string CANCELER { get; set; }
        public string CARD_CODE { get; set; }
        public long? COUNT_RESIGN_FAILED { get; set; }
        public long? COUNT_RESIGN_SUCCESS { get; set; }
        public long? COUNT_RESIGN_WAIT { get; set; }
        public long? CREATE_DATE { get; set; }
        public long? CREATE_TIME { get; set; }
        public string CREATOR { get; set; }
        public string CURRENT_DEPARTMENT_CODE { get; set; }
        public string CURRENT_DEPARTMENT_NAME { get; set; }
        public string DEPARTMENT_CODE { get; set; }
        public string DEPENDENT_CODE { get; set; }
        public long? DOB { get; set; }
        public string DOC_ROLE { get; set; }
        public long? DOCUMENT_CLOUD_ID { get; set; }
        public string DOCUMENT_CODE { get; set; }
        public long? DOCUMENT_DATE { get; set; }
        public string DOCUMENT_FILE_TYPE { get; set; }
        public string DOCUMENT_GROUP_CODE { get; set; }
        public long? DOCUMENT_GROUP_ID { get; set; }
        public string DOCUMENT_GROUP_NAME { get; set; }
        public long? DOCUMENT_GROUP_NUM_ORDER { get; set; }
        public string DOCUMENT_NAME { get; set; }
        public string DOCUMENT_NAME_UNSIGN { get; set; }
        public long? DOCUMENT_TIME { get; set; }
        public string DOCUMENT_TYPE_CODE { get; set; }
        public long? DOCUMENT_TYPE_ID { get; set; }
        public string DOCUMENT_TYPE_NAME { get; set; }
        public long? EXAM_CATEGORY_ID { get; set; }
        public string EXAM_CATEGORY_NAME { get; set; }
        public long? EXAM_CATEGORY_NUM_ORDER { get; set; }
        public string FIRST_NAME { get; set; }
        public string GENDER_CODE { get; set; }
        public string GENDER_NAME { get; set; }
        public string GROUP_CODE { get; set; }
        public short? HAS_SUB_DOCUMENT { get; set; }
        public string HEADER_URL { get; set; }
        public decimal? HEIGHT { get; set; }
        public string HIS_CODE { get; set; }
        public string HIS_ORDER { get; set; }
        public long ID { get; set; }
        public short? IS_ACTIVE { get; set; }
        public short? IS_ALLOW_PATIENT_ISSUE { get; set; }
        public short? IS_CAPTURE { get; set; }
        public short? IS_DELETE { get; set; }
        public short? IS_HAS_NOT_DAY_DOB { get; set; }
        public short? IS_HAS_ONE { get; set; }
        public short? IS_MANDATORY { get; set; }
        public short? IS_MEDICAL_PAYMENT_EVIDENCE { get; set; }
        public short? IS_MULTI_SIGN { get; set; }
        public short? IS_OUTSIDE_TREATMENT { get; set; }
        public short? IS_PATIENT_ISSUED { get; set; }
        public short? IS_SIGN_PARALLEL { get; set; }
        public short? IS_WARNING_CHANGE_DEPARTMENT { get; set; }
        public string LAST_JSON_VERSION_URL { get; set; }
        public string LAST_NAME { get; set; }
        public string LAST_VERSION_URL { get; set; }
        public string LAST_XML_VERSION_URL { get; set; }
        public long? MAIN_DOCUMENT_ID { get; set; }
        public string MEDI_ORG_CODE { get; set; }
        public string MERGE_CODE { get; set; }
        public string MODIFIER { get; set; }
        public long? MODIFY_TIME { get; set; }
        public long? NEXT_FLOW_ID { get; set; }
        public string NEXT_ROOM { get; set; }
        public string NEXT_SIGNER { get; set; }
        public long? NUM_ORDER { get; set; }
        public decimal? ORIGINAL_HIGH { get; set; }
        public long? OUT_DATE { get; set; }
        public long? OUT_TIME { get; set; }
        public string PAIR_KEY { get; set; }
        public string PAPER_NAME { get; set; }
        public string PARENT_DEPENDENT_CODE { get; set; }
        public long? PARENT_ID { get; set; }
        public string PATIENT_CODE { get; set; }
        public string PATIENT_NAME_UNSIGN { get; set; }
        public long? PATIENT_SIGNATURE_DISPLAY_TYPE { get; set; }
        public int? RAW_KIND { get; set; }
        public long? REJECT_DATE { get; set; }
        public string REJECT_REASON { get; set; }
        public long? REJECT_TIME { get; set; }
        public string REJECTER { get; set; }
        public string REQUEST_LOGINNAME { get; set; }
        public string REQUEST_USERNAME { get; set; }
        public string SIGNERS { get; set; }
        public long? STORE_TIME { get; set; }
        public string TREATMENT_CODE { get; set; }
        public long? TREATMENT_ID { get; set; }
        public string UN_SIGNERS { get; set; }
        public long? VIEW_ZOOM_PERCENT { get; set; }
        public decimal? VIR_CREATE_MONTH { get; set; }
        public decimal? VIR_CREATE_YEAR { get; set; }
        public decimal? VIR_OUT_MONTH { get; set; }
        public decimal? VIR_OUT_YEAR { get; set; }
        public string VIR_PATIENT_NAME { get; set; }
        public decimal? WIDTH { get; set; }

        //5 cột phiếu kho, tách từ HIS_CODE lúc tạo văn bản
        public string EXP_MEST_CODE { get; set; }
        public string IMP_MEST_CODE { get; set; }
        public string EXP_MEDI_STOCK_CODE { get; set; }
        public string IMP_MEDI_STOCK_CODE { get; set; }
        public string REQ_DEPARTMENT_CODE { get; set; }

        //tính tổng trên toàn tập
        public long? TOTAL_COUNT { get; set; }
    }
}
