using System.Collections.Generic;

namespace EMR.SDO
{
    public class SignPositionResultSDO
    {
        public string DocumentCode { get; set; }
        public string DocumentName { get; set; }
        public List<SignPositionDetailSDO> Signs { get; set; }

        /// Label truyen vao co tim thay trong PDF khong
        public bool IsLabelFound { get; set; }

        /// Toa do label tren PDF (null neu khong tim thay)
        public float? LabelX { get; set; }
        public float? LabelY { get; set; }
        public float? LabelWidth { get; set; }
        public float? LabelHeight { get; set; }
        public int? LabelPageNumber { get; set; }
    }

    public class SignPositionDetailSDO
    {
        public long SignId { get; set; }
        public long NumOrder { get; set; }
        public string Loginname { get; set; }
        public string Username { get; set; }
        public string Title { get; set; }
        public string DepartmentName { get; set; }
        public string FlowName { get; set; }
        public string FlowCode { get; set; }
        public bool IsSigned { get; set; }

        // Vi tri ky tren PDF
        public float CoorXRectangle { get; set; }
        public float CoorYRectangle { get; set; }
        public int PageNumber { get; set; }
        public int MaxPageNumber { get; set; }

        // Thong tin tu SINGLE_KEY__COMMENT_SIGN__ (neu co)
        public bool IsSignKeyFound { get; set; }
        public string SignKeySigner { get; set; }
        public int? SignKeyTypeDisplay { get; set; }
        public int? SignKeyTextPosition { get; set; }
        public int? SignKeyFontSize { get; set; }
        public float? SignKeyWidth { get; set; }
        public float? SignKeyHeight { get; set; }

        // Nguon vi tri: "LABEL", "SIGN_KEY" hoac "SIGN"
        public string PositionSource { get; set; }
    }
}
