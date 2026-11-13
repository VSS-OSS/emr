using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.ConfigManager
{
    public class EmrSignerCFG
    {
        private const string CFG__EMR_SIGNER__AUTO_UPDATE_SIGN_IMAGE = "EMR.EMR_SIGNER.AUTO_UPDATE_SIGN_IMAGE";

        //
        /// <summary>
        /// tự động cập nhật ảnh chữ ký từ hệ thống chứng thư (chỉ hỗ trợ trong trường hợp sử dụng HSM EasySign v5.0 của SoftDream)
        /// </summary>
        public enum AutoUpdateSignImageOption
        {
            /// <summary>
            /// Tự động tải và lưu vào thông tin người ký.
            /// </summary>
            SIGN_IMAGE_AUTO_UPLOAD_AND_SAVE = 1,
            /// <summary>
            /// Tự động tải mỗi lần ký
            /// </summary>
            SIGN_IMAGE_AUTO_UPLOAD = 2,
        }
        private static AutoUpdateSignImageOption? autoUpdateSignImage;
        public static AutoUpdateSignImageOption AUTO_UPDATE_SIGN_IMAGE
        {
            get
            {
                if (!autoUpdateSignImage.HasValue)
                {
                    autoUpdateSignImage = (AutoUpdateSignImageOption)ConfigUtil.GetIntConfig(CFG__EMR_SIGNER__AUTO_UPDATE_SIGN_IMAGE);
                }
                return autoUpdateSignImage.Value;
            }
        }

        public static void Reload()
        {
            autoUpdateSignImage = (AutoUpdateSignImageOption)ConfigUtil.GetIntConfig(CFG__EMR_SIGNER__AUTO_UPDATE_SIGN_IMAGE);
        }
    }
}
