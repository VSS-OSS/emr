using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using EMR.GetManager.GetSignTempBO;
using EMR.UTILITY;
using System.Collections.Generic;

namespace EMR.CheckBusiness.EmrSignTemp
{
    public class EmrSignTempCheckVerifyCode
    {
        public static bool Verify(CommonParam param, string code)
        {
            bool result = true;
            try
            {
                EMR_SIGN_TEMP raw = new GetSignTempBusiness().Get<EMR_SIGN_TEMP>(code);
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

        public static bool Verify(CommonParam param, string code, ref EMR_SIGN_TEMP raw)
        {
            bool result = true;
            try
            {
                raw = new GetSignTempBusiness().Get<EMR_SIGN_TEMP>(code);
                if (raw == null)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new Exception("SIGN_TEMP_CODE invalid");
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
