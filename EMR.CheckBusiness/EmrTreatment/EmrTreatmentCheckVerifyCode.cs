using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using EMR.GetManager.GetTreatmentBO;
using EMR.UTILITY;
using System.Collections.Generic;

namespace EMR.CheckBusiness.EmrTreatment
{
    public class EmrTreatmentCheckVerifyCode
    {
        public static bool Verify(CommonParam param, string code)
        {
            bool result = true;
            try
            {
                EMR_TREATMENT raw = new GetTreatmentBusiness().Get<EMR_TREATMENT>(code);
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

        public static bool Verify(CommonParam param, string code, ref EMR_TREATMENT raw)
        {
            bool result = true;
            try
            {
                raw = new GetTreatmentBusiness().Get<EMR_TREATMENT>(code);
                if (raw == null)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new Exception("TREATMENT_CODE invalid");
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

        public static bool VerifyNoSetError(CommonParam param, string code, ref EMR_TREATMENT raw)
        {
            bool result = true;
            try
            {
                raw = new GetTreatmentBusiness().Get<EMR_TREATMENT>(code);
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
