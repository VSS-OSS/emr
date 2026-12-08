using EMR.EFMODEL.DataModels;
using Inventec.Sign.ViettelCa.Model;
using System;
using System.Collections.Generic;

namespace EMR.HSMServer
{
    public class HSMData
    {
        public string Id { get; set; }
        public string Cmnd { get; set; }
        public string Key { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string SecretKey { get; set; }
        public string HsmUserCode { get; set; }
        public string HsmType { get; set; }
        public bool IsUsingCertFileLocal { get; set; }
        public string CertFilePassword { get; set; }

        public SignHashData signHashData { get; set; }

        public bool IsPatientSign { get; set; }

        /// <summary>
        /// Chỉ ký bằng phiên đã lưu của người ký, không mở phiên mới và không xóa phiên khi lỗi.
        /// Dùng khi tài khoản khác ký hộ (GetAuthenJson/UpdateAuthen đã trỏ về phiên của người ký).
        /// </summary>
        public bool IsUseSavedSessionOnly { get; set; }

        /// <summary>
        /// Văn bản đang ký. Dùng khi 1 văn bản cần ký hash nhiều lần (ký duyệt ký tất cả các trang,
        /// mỗi trang gọi SignHash 1 lần) để processor (vd Viettel) gửi đúng văn bản sang HSM.
        /// Null -> processor tự lấy theo thứ tự trong signHashData.documents.
        /// </summary>
        public Document CurrentDocument { get; set; }

        public Func<long, List<EMR_SIGNER_AUTH_TOKEN>> GetAuthenJson { get; set; }
        public Action<string, long?, long?, bool> UpdateAuthen { get; set; }
    }
}
