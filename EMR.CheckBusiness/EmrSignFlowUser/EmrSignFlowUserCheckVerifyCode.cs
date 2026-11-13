using Inventec.Core;
using System;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetEmrSignFlowUserBO;
using EMR.UTILITY;
using System.Collections.Generic;

namespace EMR.CheckBusiness.EmrSignFlowUser
{
    public class EmrSignFlowUserCheckVerifyCode
    {
        public static bool Verify(CommonParam param, string code)
        {
            bool result = true;
            try
            {
                EMR_SIGN_FLOW_USER raw = new GetEmrSignFlowUserBusiness().Get<EMR_SIGN_FLOW_USER>(code);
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

        public static bool Verify(CommonParam param, string code, ref EMR_SIGN_FLOW_USER raw)
        {
            bool result = true;
            try
            {
                raw = new GetEmrSignFlowUserBusiness().Get<EMR_SIGN_FLOW_USER>(code);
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

        public static bool VerifyNoSetError(CommonParam param, string code, ref EMR_SIGN_FLOW_USER raw)
        {
            bool result = true;
            try
            {
                raw = new GetEmrSignFlowUserBusiness().Get<EMR_SIGN_FLOW_USER>(code);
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
