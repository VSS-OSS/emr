using EMR.TDO;
using EMR.UTILITY;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.CheckBusiness.EmrSign
{
    public class EmrSignCheckVerifyIsSigned
    {
        public static bool Verify(CommonParam param, List<SignTDO> listTDO)
        {
            bool valid = true;
            try
            {
                if (listTDO != null && listTDO.Count > 0 && listTDO.Exists(o => o.IsSigned))
                {
                    List<SignTDO> signed = listTDO.Where(o => o.IsSigned).ToList();

                    if (signed.Exists(e => !e.SignTime.HasValue))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongCoThoiGianKy);
                        return false;
                    }

                    if (listTDO.Exists(o => !o.IsSigned && o.NumOrder < signed.Max(m => m.NumOrder)))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__ThuTuKyKhongHopLe);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }
    }
}
