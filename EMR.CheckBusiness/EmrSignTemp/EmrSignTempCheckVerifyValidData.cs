using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using EMR.UTILITY;
using EMR.SDO;

namespace EMR.CheckBusiness.EmrSignTemp
{
    public class EmrSignTempCheckVerifyValidData
    {
        public static bool Verify(CommonParam param, EMR_SIGN_TEMP data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrWhiteSpace(data.SIGN_TEMP_CODE)) throw new ArgumentNullException("data.SIGN_TEMP_CODE");
                if (String.IsNullOrWhiteSpace(data.SIGN_TEMP_NAME)) throw new ArgumentNullException("data.SIGN_TEMP_NAME");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool Verify(CommonParam param, List<EMR_SIGN_TEMP> datas)
        {
            bool result = true;
            try
            {
                if (datas == null) throw new ArgumentNullException("datas");
                foreach (var data in datas)
                {
                    result = result && Verify(param, data);
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool Verify(CommonParam param, EmrSignTempSDO data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrWhiteSpace(data.SignTempCode)) throw new ArgumentNullException("data.SignTempCode");
                if (String.IsNullOrWhiteSpace(data.SignTempName)) throw new ArgumentNullException("data.SignTempName");
                if (data.SignOrders == null || data.SignOrders.Count <= 0) throw new ArgumentNullException("data.SignOrders");

                if (data.SignOrders.Any(a => a.NumOrder <= 0))
                {
                    throw new ArgumentNullException("SignOrder.NumOrder");
                }

                if (data.SignOrders.Any(a => (a.SignerId.HasValue && a.IsPatientSign) || (!a.SignerId.HasValue && !a.IsPatientSign)))
                {
                    throw new ArgumentNullException("SignOrder.SignerId && SignOrder.IsPatientSign");
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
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
