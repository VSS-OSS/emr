using Inventec.Core;
using System;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetEmrExamCategoryBO;
using EMR.UTILITY;
using System.Collections.Generic;

namespace EMR.CheckBusiness.EmrExamCategory
{
    public class EmrExamCategoryCheckVerifyCode
    {
        public static bool Verify(CommonParam param, string code)
        {
            bool result = true;
            try
            {
                EMR_EXAM_CATEGORY raw = new GetEmrExamCategoryBusiness().Get<EMR_EXAM_CATEGORY>(code);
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

        public static bool Verify(CommonParam param, string code, ref EMR_EXAM_CATEGORY raw)
        {
            bool result = true;
            try
            {
                raw = new GetEmrExamCategoryBusiness().Get<EMR_EXAM_CATEGORY>(code);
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

        public static bool VerifyNoSetError(CommonParam param, string code, ref EMR_EXAM_CATEGORY raw)
        {
            bool result = true;
            try
            {
                raw = new GetEmrExamCategoryBusiness().Get<EMR_EXAM_CATEGORY>(code);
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
