using System.Collections.Generic;
using EMR.EFMODEL.DataModels;

namespace EMR.SDO
{
    /// <summary>
    /// Quy uoc ROW_STATE cho moi item trong batch SaveAll.
    /// </summary>
    public static class RowStateSDO
    {
        public const string NEW = "NEW";
        public const string UPDATED = "UPDATED";
        public const string DELETED = "DELETED";
        public const string UNCHANGED = "UNCHANGED";
    }

    /// <summary>
    /// Request cho POST /api/EmrExamCategory/SaveAll.
    /// Gom 2 list: Loai xet nghiem + Rule ghep cap.
    /// </summary>
    public class EmrExamCategorySaveAllSDO
    {
        public List<EmrExamCategoryItemSDO> Categories { get; set; }
        public List<EmrDocumentPairRuleItemSDO> Rules { get; set; }
    }

    /// <summary>
    /// 1 dong trong grid Loai xet nghiem.
    /// </summary>
    public class EmrExamCategoryItemSDO
    {
        public long ID { get; set; }                  // > 0 neu UPDATED/DELETED, <= 0 neu NEW
        public long? TEMP_ID { get; set; }            // chi co cho NEW (vd: -1, -2, -3...)
        public string GROUP_CODE { get; set; }
        public string CATEGORY_CODE { get; set; }
        public string CATEGORY_NAME { get; set; }
        public long NUM_ORDER { get; set; }
        public string ROW_STATE { get; set; }         // "NEW" | "UPDATED" | "DELETED" | "UNCHANGED"
    }

    /// <summary>
    /// 1 dong trong grid Rule ghep cap.
    /// EXAM_CATEGORY_ID co the la TEMP_ID am neu tham chieu category NEW chua tao.
    /// </summary>
    public class EmrDocumentPairRuleItemSDO
    {
        public long ID { get; set; }
        public string GROUP_CODE { get; set; }
        public long? EXAM_CATEGORY_ID { get; set; }   // > 0: ID thuc; < 0: TEMP_ID am tham chieu category NEW
        public string PATTERN { get; set; }
        public string MATCH_TYPE { get; set; }        // PREFIX | CONTAINS | REGEX
        public string KEY_EXTRACTOR { get; set; }     // seg[N] hoac seg[N]+seg[M]
        public long NUM_ORDER { get; set; }
        public string ROW_STATE { get; set; }
    }

    /// <summary>
    /// Response sau khi luu thanh cong. FE refresh grid bang du lieu nay.
    /// </summary>
    public class EmrExamCategorySaveAllResultSDO
    {
        public List<EMR_EXAM_CATEGORY> Categories { get; set; }
        public List<EMR_DOCUMENT_PAIR_RULE> Rules { get; set; }
    }
}
