using EMR.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Core;
using EMR.UTILITY;
using EMR.EFMODEL.DataModels;
using EMR.SDO;

namespace EMR.CheckBusiness.EmrSignOrder
{
    public class EmrSignOrderCheckVerifyDuplicate
    {
        public static bool Verify(CommonParam param, List<EmrSignOrderSDO> listSDO)
        {
            bool valid = true;
            try
            {
                if (listSDO != null && listSDO.Count > 0)
                {
                    if (listSDO.GroupBy(g => g.SignerId).ToList().Exists(e => e.Count() > 1))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__MotTaiKhoanDuocThietLapKyHaiLan);
                        return false;
                    }

                    if (listSDO.GroupBy(g => g.NumOrder).ToList().Exists(e => e.Count() > 1))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__TonTaiSoThuTuKyTrungNhau);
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
