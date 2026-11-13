using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Core;
using System;

namespace EMR.CheckBusiness.EmrSign
{
    /// <summary>
    /// Ghi chu kem chu ky (EmrSignHsmSDO.Description) sau khi noi voi ghi chu cu cua dong ky
    /// khong duoc vuot qua co cot EMR_SIGN.DESCRIPTION (VARCHAR2 4000 BYTE).
    /// Dung cho luong benh nhan / nguoi nha ky khi khoa EMR.EMR_SIGN.PATIENT_SIGN_DESCRIPTION_INFO.OPTION = 1.
    /// </summary>
    public class EmrSignCheckVerifyDescriptionLength
    {
        public const int DESCRIPTION_MAX_BYTE = 4000;

        /// <summary>Dau noi giua ghi chu cu va ghi chu moi, cung cach noi dang dung o cac behavior ky</summary>
        public const string DESCRIPTION_SEPARATOR = "<br>";

        public static bool Verify(CommonParam param, EMR_SIGN data, string description)
        {
            bool result = true;
            try
            {
                if (String.IsNullOrWhiteSpace(description))
                {
                    return true;
                }
                string oldDescription = data != null ? data.DESCRIPTION : null;
                string merged = !String.IsNullOrWhiteSpace(oldDescription) ? string.Format("{0}{1}{2}", oldDescription, DESCRIPTION_SEPARATOR, description) : description;
                int byteCount = System.Text.Encoding.UTF8.GetByteCount(merged);
                if (byteCount > DESCRIPTION_MAX_BYTE)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__GhiChuKemChuKyQuaDai);
                    Inventec.Common.Logging.LogSystem.Warn(string.Format("Ghi chu kem chu ky qua dai: {0} byte > {1} byte. SIGN_ID={2}", byteCount, DESCRIPTION_MAX_BYTE, data != null ? data.ID : 0));
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }
    }
}
