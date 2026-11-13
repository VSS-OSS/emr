using Inventec.Core;
using System;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetEmrDocumentPairRuleBO;
using EMR.UTILITY;
using System.Collections.Generic;

namespace EMR.CheckBusiness.EmrDocumentPairRule
{
    public class EmrDocumentPairRuleCheckVerifyCode
    {
        public static bool Verify(CommonParam param, string code)
        {
            bool result = true;
            try
            {
                EMR_DOCUMENT_PAIR_RULE raw = new GetEmrDocumentPairRuleBusiness().Get<EMR_DOCUMENT_PAIR_RULE>(code);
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

        public static bool Verify(CommonParam param, string code, ref EMR_DOCUMENT_PAIR_RULE raw)
        {
            bool result = true;
            try
            {
                raw = new GetEmrDocumentPairRuleBusiness().Get<EMR_DOCUMENT_PAIR_RULE>(code);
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

        public static bool VerifyNoSetError(CommonParam param, string code, ref EMR_DOCUMENT_PAIR_RULE raw)
        {
            bool result = true;
            try
            {
                raw = new GetEmrDocumentPairRuleBusiness().Get<EMR_DOCUMENT_PAIR_RULE>(code);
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
