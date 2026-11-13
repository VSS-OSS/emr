using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.CheckBusiness.EmrSign
{
    public class EmrSignCheckVerifyDeleteDocument
    {
        public static bool Verify(CommonParam param, List<EMR_SIGN> emrSigns, EMR_DOCUMENT document)
        {
            bool result = true;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                if (emrSigns != null && emrSigns.Count > 1 && document != null)
                {
                    var lstSign = emrSigns.Where(o => o.VERSION_ID.HasValue && o.SIGN_TIME.HasValue).ToList();//danh sách người đã ký
                    foreach (var sign in emrSigns)
                    {
                        //Với văn bản ký theo luồng có nhiều người ký
                        if (document.IS_SIGN_PARALLEL != Constant.IS_TRUE)
                        {
                            //Nếu tất cả người ký theo luồng đã ký hết người hủy không phải người ký cuối cùng-> ko hủy vb
                            if (lstSign != null && lstSign.Count == emrSigns.Count)
                            {
                                var signTimeMax = lstSign.Max(s => s.SIGN_TIME);
                                if (sign.LOGINNAME == loginname && sign.SIGN_TIME != signTimeMax)
                                {
                                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign_BanKhongPhaiNguoiKyCuoiCung);
                                    return false;
                                }
                            }
                        }
                    }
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
