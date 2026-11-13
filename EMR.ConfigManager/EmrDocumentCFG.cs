using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.ConfigManager
{
    public class EmrDocumentCFG
    {
        private const string CONFIG_KEY__NOTIFY_NEXT_SIGNER = "EMR.EMR_DOCUMENT.WAIT_SIGN.NOTIFY";
        private const string CONFIG_KEY__BLOCK_WHEN_STORED = "EMR.EMR_TREATMENT.BLOCK_WHEN_STORED";
        private const string CONFIG_KEY__WARTERMARK__VALUE_OPTION = "EMR.EMR_DOCUMENT.WARTERMARK.VALUE_OPTION";
        private const string CONFIG_KEY__PRINT_USING_WARTERMARK__OPTION = "EMR.DOCUMENT.PRINT_USING_WARTERMARK.OPTION";
        private const string CONFIG_KEY__SIGNATURE_APPEARANCE__OPTION = "EMR.EMR_SIGN.SIGNATURE_APPEARANCE_OPTION";
        private const string CONFIG_KEY__DELETE_FILE__OPTION = "EMR.EMR_DOCUMENT.DELETE_FILE_OPTION";
        private const string CONFIG_KEY__BLOCK_WHEN_APPROVAL_STORE = "BLOCK_WHEN_APPROVAL_STORE";

        private static bool? notifyNextSigner = null;
        public static bool NOTIFY_NEXT_SIGNER
        {
            get
            {
                if (!notifyNextSigner.HasValue)
                {
                    notifyNextSigner = ConfigUtil.GetIntConfig(CONFIG_KEY__NOTIFY_NEXT_SIGNER) == 1;
                }
                return notifyNextSigner.Value;
            }
        }

        private static bool? blockWhenStored = null;
        public static bool BLOCK_WHEN_STORED
        {
            get
            {
                if (!blockWhenStored.HasValue)
                {
                    blockWhenStored = ConfigUtil.GetIntConfig(CONFIG_KEY__BLOCK_WHEN_STORED) == 1;
                }
                return blockWhenStored.Value;
            }
        }

        private static string watermarkValueOption = null;
        public static string WARTERMARK__VALUE_OPTION
        {
            get
            {
                if (String.IsNullOrWhiteSpace(watermarkValueOption))
                {
                    watermarkValueOption = ConfigUtil.GetStrConfig(CONFIG_KEY__WARTERMARK__VALUE_OPTION);
                }
                return watermarkValueOption;
            }
        }

        private static bool? printUsingWartermarkOption;
        public static bool PRINT_USING_WARTERMARK__OPTION
        {
            get
            {
                if (printUsingWartermarkOption == null)
                {
                    printUsingWartermarkOption = ConfigUtil.GetIntConfig(CONFIG_KEY__PRINT_USING_WARTERMARK__OPTION) == 1;
                }
                return printUsingWartermarkOption.Value;
            }
        }

        private static string SignatureAppearanceOption = null;
        public static string SIGNATURE_APPEARANCE__OPTION
        {
            get
            {
                if (String.IsNullOrWhiteSpace(SignatureAppearanceOption))
                {
                    SignatureAppearanceOption = ConfigUtil.GetStrConfig(CONFIG_KEY__SIGNATURE_APPEARANCE__OPTION);
                }
                return SignatureAppearanceOption;
            }
        }

        private static bool? deleteFileOption;
        public static bool DELETE_FILE__OPTION
        {
            get
            {
                if (deleteFileOption == null)
                {
                    deleteFileOption = ConfigUtil.GetIntConfig(CONFIG_KEY__DELETE_FILE__OPTION) == 1;
                }
                return deleteFileOption.Value;
            }
        }

        private static bool? blockWhenApprovalStore = null;
        public static bool BLOCK_WHEN_APPROVAL_STORE
        {
            get
            {
                if (!blockWhenApprovalStore.HasValue)
                {
                    blockWhenApprovalStore = ConfigUtil.GetIntConfig(CONFIG_KEY__BLOCK_WHEN_APPROVAL_STORE) == 1;
                }
                return blockWhenApprovalStore.Value;
            }
        }

        /// <summary>
        /// Đường đọc danh sách "văn bản chờ ký" của API EmrDocument/GetView (NEXT_SIGNER__EXACT):
        ///   0 = suy diễn từ 3 bảng như cũ (MẶC ĐỊNH), 1 = đọc bảng chiếu
        ///   DOC_PENDING_SIGNER_EMR, 2 = dual-read đối chiếu (trả kết quả đường cũ).
        /// Rollback = đặt config về 0.
        ///
        /// Giá trị được GIỮ ở EMR.GetManager...V.EmrDocumentPendingSignerCFG (không phải ở đây)
        /// vì EMR.ConfigManager đã tham chiếu EMR.GetManager nên GetManager - nơi thực sự đọc
        /// config này - không thể tham chiếu ngược lại ConfigManager. Property + dòng trong
        /// Reload() dưới đây giữ cho điểm tra cứu và đường /Config/ResetAll vẫn là một chỗ.
        /// </summary>
        public static int PENDING_SIGNER__OPTION
        {
            get
            {
                return EMR.GetManager.GetDocumentBO.EmrDocument.V.EmrDocumentPendingSignerCFG.OPTION;
            }
        }

        public static void Reload()
        {
            notifyNextSigner = ConfigUtil.GetIntConfig(CONFIG_KEY__NOTIFY_NEXT_SIGNER) == 1;
            blockWhenStored = ConfigUtil.GetIntConfig(CONFIG_KEY__BLOCK_WHEN_STORED) == 1;
            watermarkValueOption = ConfigUtil.GetStrConfig(CONFIG_KEY__WARTERMARK__VALUE_OPTION);
            printUsingWartermarkOption = ConfigUtil.GetIntConfig(CONFIG_KEY__PRINT_USING_WARTERMARK__OPTION) == 1;
            SignatureAppearanceOption = ConfigUtil.GetStrConfig(CONFIG_KEY__SIGNATURE_APPEARANCE__OPTION);
            deleteFileOption = ConfigUtil.GetIntConfig(CONFIG_KEY__DELETE_FILE__OPTION) == 1;
            blockWhenApprovalStore = ConfigUtil.GetIntConfig(CONFIG_KEY__BLOCK_WHEN_APPROVAL_STORE) == 1;
            EMR.GetManager.GetDocumentBO.EmrDocument.V.EmrDocumentPendingSignerCFG.Reload();
        }
    }
}
