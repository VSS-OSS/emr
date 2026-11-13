using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetConfigBO;

namespace EMR.GetManager.GetDocumentBO.EmrDocument.V
{
    /// <summary>
    /// Config chọn ĐƯỜNG ĐỌC danh sách "văn bản chờ ký" (pre-fetch của EmrDocument/GetView khi có
    /// NEXT_SIGNER__EXACT). Key: EMR.EMR_DOCUMENT.PENDING_SIGNER.OPTION
    ///   0 = suy diễn từ 3 bảng như cũ (BuildPendingIdSubQuery) — MẶC ĐỊNH,
    ///   1 = đọc bảng chiếu DOC_PENDING_SIGNER_EMR (do trigger DB duy trì),
    ///   2 = dual-read: chạy cả 2 nguồn, log lệch (PENDING_SIGNER_DIFF), TRẢ kết quả đường cũ.
    /// Rollback = đặt config về 0 (đường cũ còn nguyên trong code).
    ///
    /// VÌ SAO KHÔNG NẰM HẲN TRONG EMR.ConfigManager.EmrDocumentCFG: EMR.ConfigManager ĐÃ tham
    /// chiếu EMR.GetManager (ConfigManager.Loader dùng EMR.GetManager.GetConfigBO để nạp
    /// EMR_CONFIG), nên EMR.GetManager KHÔNG thể tham chiếu ngược lại ConfigManager (vòng lặp
    /// project reference -> không build được). Vì vậy giá trị được đọc tại chỗ bằng chính
    /// GetConfigBO của GetManager; EmrDocumentCFG.PENDING_SIGNER__OPTION chỉ trả về giá trị này
    /// và EmrDocumentCFG.Reload() gọi Reload() ở đây, nên đường /api/Config/ResetAll hiện có vẫn
    /// làm mới được config này (chiều ConfigManager -> GetManager là chiều hợp lệ).
    /// </summary>
    public class EmrDocumentPendingSignerCFG
    {
        public const string CONFIG_KEY__PENDING_SIGNER__OPTION = "EMR.EMR_DOCUMENT.PENDING_SIGNER.OPTION";

        /// <summary>Suy diễn từ 3 bảng như cũ. Mặc định cho MỌI trường hợp thiếu config/lỗi đọc.</summary>
        public const int OPTION__LEGACY = 0;

        /// <summary>Đọc bảng chiếu DOC_PENDING_SIGNER_EMR.</summary>
        public const int OPTION__PROJECTION = 1;

        /// <summary>Chạy cả 2 nguồn để đối chiếu, trả kết quả đường cũ.</summary>
        public const int OPTION__DUAL_READ = 2;

        private static readonly object thisLock = new object();

        private static int? option = null;

        public static int OPTION
        {
            get
            {
                if (!option.HasValue)
                {
                    lock (thisLock)
                    {
                        if (!option.HasValue)
                        {
                            option = LoadOption();
                        }
                    }
                }
                return option.Value;
            }
        }

        public static void Reload()
        {
            lock (thisLock)
            {
                option = LoadOption();
            }
        }

        /// <summary>
        /// Đọc EMR_CONFIG theo KEY, ưu tiên VALUE rồi DEFAULT_VALUE (giống ConfigUtil.GetStrConfig).
        /// Thiếu config / parse lỗi / exception -> 0 (đường cũ): deploy app KHÔNG đổi hành vi khi
        /// DB chưa có bảng chiếu, nên thứ tự release DB-trước-app luôn an toàn.
        /// </summary>
        private static int LoadOption()
        {
            int result = OPTION__LEGACY;
            try
            {
                EMR_CONFIG config = new GetConfigBusiness().Get<EMR_CONFIG>(CONFIG_KEY__PENDING_SIGNER__OPTION);
                if (config != null)
                {
                    string value = !String.IsNullOrEmpty(config.VALUE) ? config.VALUE : config.DEFAULT_VALUE;
                    int parsed;
                    if (!String.IsNullOrWhiteSpace(value) && int.TryParse(value.Trim(), out parsed))
                    {
                        result = parsed;
                    }
                }
                LogSystem.Info("EmrDocumentPendingSignerCFG.LoadOption: " + CONFIG_KEY__PENDING_SIGNER__OPTION + " = " + result);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = OPTION__LEGACY;
            }
            return result;
        }
    }
}
