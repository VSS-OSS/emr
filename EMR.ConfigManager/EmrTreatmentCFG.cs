using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.ConfigManager
{
    public class EmrTreatmentCFG
    {
        private const string CFG__APPROVAL_SIGN__SIGN_DISPLAY_OPTION = "EMR.EMR_TREATMENT.APPROVAL_SIGN.SIGN_DISPLAY_OPTION";
        private const string CFG__APPROVAL_SIGN__SIGN_INFO_DISPLAY_OPTION = "EMR.EMR_TREATMENT.APPROVAL_SIGN.SIGN_INFO_DISPLAY_OPTION";
        private const string CFG__STORED_MUST_REQ_TO_VIEW = "EMR.EMR_TREATMENT.STORED_MUST_REQ_TO_VIEW";

        private static int? approvalSignSignDisplayOption;
        public static int APPROVAL_SIGN__SIGN_DISPLAY_OPTION
        {
            get
            {
                if (!approvalSignSignDisplayOption.HasValue)
                {
                    approvalSignSignDisplayOption = ConfigUtil.GetIntConfig(CFG__APPROVAL_SIGN__SIGN_DISPLAY_OPTION);
                }
                return approvalSignSignDisplayOption.Value;
            }
        }

        private static int? approvalSignSignInfoDisplayOption;
        public static int APPROVAL_SIGN__SIGN_INFO_DISPLAY_OPTION
        {
            get
            {
                if (!approvalSignSignInfoDisplayOption.HasValue)
                {
                    approvalSignSignInfoDisplayOption = ConfigUtil.GetIntConfig(CFG__APPROVAL_SIGN__SIGN_INFO_DISPLAY_OPTION);
                }
                return approvalSignSignInfoDisplayOption.Value;
            }
        }
        private static bool? storedMustReqToView = null;
        public static bool STORED_MUST_REQ_TO_VIEW
        {
            get
            {
                if (!storedMustReqToView.HasValue)
                {
                    storedMustReqToView = ConfigUtil.GetIntConfig(CFG__STORED_MUST_REQ_TO_VIEW) == 1;
                }
                return storedMustReqToView.Value;
            }
        }
        public static void Reload()
        {
            approvalSignSignDisplayOption = ConfigUtil.GetIntConfig(CFG__APPROVAL_SIGN__SIGN_DISPLAY_OPTION);
            approvalSignSignInfoDisplayOption = ConfigUtil.GetIntConfig(CFG__APPROVAL_SIGN__SIGN_INFO_DISPLAY_OPTION);
            storedMustReqToView = ConfigUtil.GetIntConfig(CFG__STORED_MUST_REQ_TO_VIEW) == 1;
        }
    }
}
