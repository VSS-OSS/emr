using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using EMR.GetManager.GetDeviceBO;
using EMR.UTILITY;
using System.Collections.Generic;
using EMR.GetManager.GetDeviceBO.EmrDevice.Ev;

namespace EMR.CheckBusiness.EmrDevice
{
    public class EmrDeviceCheckVerifyCode
    {
        public static bool Verify(CommonParam param, string code)
        {
            bool result = true;
            try
            {
                EMR_DEVICE raw = new GetDeviceBusiness().Get<EMR_DEVICE>(code);
                if (raw == null)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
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

        public static bool Verify(CommonParam param, string code, ref EMR_DEVICE raw)
        {
            bool result = true;
            try
            {
                raw = new GetDeviceBusiness().Get<EMR_DEVICE>(code);
                if (raw == null)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new Exception("DEVICE_CODE invalid");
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

        public static bool VerifyNoSetError(CommonParam param, string code, ref List<EMR_DEVICE> lstDevice)
        {
            bool result = true;
            try
            {
                EmrDeviceFilterQuery filter = new EmrDeviceFilterQuery();
                filter.DEVICE_CODE = code;
                lstDevice = new GetDeviceBusiness().Get<List<EMR_DEVICE>>(filter);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool VerifyTokenDeviceNoSetError(CommonParam param, string tokenDevice, ref List<EMR_DEVICE> lstDevice)
        {
            bool result = true;
            try
            {
                EmrDeviceFilterQuery filter = new EmrDeviceFilterQuery();
                filter.TOKEN_DEVICE = tokenDevice;
                lstDevice = new GetDeviceBusiness().Get<List<EMR_DEVICE>>(filter);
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
