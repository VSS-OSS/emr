using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using EMR.GetManager.GetConfigBO;
using EMR.UTILITY;
using System.Collections.Generic;

namespace EMR.CheckBusiness.EmrConfig
{
    public class EmrConfigCheckVerifyKey
    {
        public static bool Verify(CommonParam param, string key)
        {
            bool result = true;
            try
            {
                EMR_CONFIG raw = new GetConfigBusiness().Get<EMR_CONFIG>(key);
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

        public static bool Verify(CommonParam param, string key, ref EMR_CONFIG raw)
        {
            bool result = true;
            try
            {
                raw = new GetConfigBusiness().Get<EMR_CONFIG>(key);
                if (raw == null)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new Exception("KEY invalid");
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

        public static bool VerifyNoSetError(CommonParam param, string key, ref EMR_CONFIG raw)
        {
            bool result = true;
            try
            {
                raw = new GetConfigBusiness().Get<EMR_CONFIG>(key);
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
