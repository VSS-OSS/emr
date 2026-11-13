using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using EMR.GetManager.GetDeviceBO;
using EMR.UTILITY;
using System.Collections.Generic;

namespace EMR.CheckBusiness.EmrDevice
{
    public class EmrDeviceCheckVerifyId
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool result = true;
            try
            {
                EMR_DEVICE raw = new GetDeviceBusiness().Get<EMR_DEVICE>(id);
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

        public static bool Verify(CommonParam param, long id, ref EMR_DEVICE raw)
        {
            bool result = true;
            try
            {
                raw = new GetDeviceBusiness().Get<EMR_DEVICE>(id);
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

        public static bool Verify(CommonParam param, List<long> ids, ref List<EMR_DEVICE> listRaw)
        {
            bool result = true;
            try
            {
                List<EMR_DEVICE> lstData = new GetDeviceBusiness().Get<List<EMR_DEVICE>>(ids);
                if (lstData == null || lstData.Count != ids.Count)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    Inventec.Common.Logging.LogSystem.Error("Ds ids khong chinh xac hoac co id trung nhau");
                }
                listRaw = lstData;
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
