using EMR.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Core;
using EMR.UTILITY;
using EMR.EFMODEL.DataModels;

namespace EMR.CheckBusiness.EmrSign
{
    public class EmrSignCheckVerifyDuplicate
    {
        /// <summary>
        /// All rows belong to one patient (multi signing keeps previous patient signatures as history rows)
        /// </summary>
        private static bool IsSamePatientRows(List<EMR_SIGN> signs)
        {
            return signs != null && signs.Count > 0
                && signs.All(o => !String.IsNullOrWhiteSpace(o.PATIENT_CODE) && String.IsNullOrWhiteSpace(o.LOGINNAME))
                && signs.Select(o => o.PATIENT_CODE).Distinct().Count() == 1;
        }

        public static bool Verify(CommonParam param, List<SignTDO> listTDO)
        {
            bool valid = true;
            try
            {
                if (listTDO != null && listTDO.Count > 0)
                {
                    if (listTDO.Where(o => o.SignerId.HasValue).GroupBy(g => g.SignerId).ToList().Exists(e => e.Count() > 1))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__MotTaiKhoanDuocThietLapKyHaiLan);
                        return false;
                    }

                    if (listTDO.Where(o => !String.IsNullOrWhiteSpace(o.Loginname)).GroupBy(g => g.Loginname).ToList().Exists(e => e.Count() > 1))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__MotTaiKhoanDuocThietLapKyHaiLan);
                        return false;
                    }

                    if (listTDO.GroupBy(g => g.NumOrder).ToList().Exists(e => e.Count() > 1))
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

        public static bool Verify(CommonParam param, List<EMR_SIGN> listSign)
        {
            bool valid = true;
            try
            {
                if (listSign != null && listSign.Count > 0)
                {
                    if (listSign.Where(o => !String.IsNullOrWhiteSpace(o.LOGINNAME)).GroupBy(g => g.LOGINNAME).ToList().Exists(e => e.Count() > 1))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__MotTaiKhoanDuocThietLapKyHaiLan);
                        return false;
                    }

                    if (listSign.Where(o => o.FLOW_ID.HasValue).GroupBy(g => g.FLOW_ID.Value).ToList().Exists(e => e.Count() > 1))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__MotBuocKyDuocThietLapKyHaiLan);
                        return false;
                    }

                    //Rows of the same patient sharing NUM_ORDER are history rows of patient multi signing -> not duplicated
                    if (listSign.GroupBy(g => g.NUM_ORDER).ToList().Exists(e => e.Count() > 1 && !IsSamePatientRows(e.ToList())))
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
