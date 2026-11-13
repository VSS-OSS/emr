using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.CheckBusiness.EmrTreatment
{
    public class EmrTreatmentCheckVerifyApprovalStore
    {
        public static bool Verify(CommonParam param, EMR_TREATMENT raw)
        {
            bool result = true;
            try
            {
                bool valid = true;

                valid = valid && raw != null;
                valid = valid && EMR.ConfigManager.EmrDocumentCFG.BLOCK_WHEN_APPROVAL_STORE;
                if (valid)
                {
                    if (raw.APPROVAL_STORE_STT_ID == 1 && raw.APPROVAL_TIME.HasValue)
                    {
                        result = false;
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrTreatment__HoSoDaChotDuyetTrenHIS);
                    }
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

        public static bool Verify(CommonParam param, List<EMR_TREATMENT> raws)
        {
            bool result = true;
            try
            {
                if (raws != null && raws.Count > 0)
                {
                    foreach (var raw in raws)
                    {
                        result = result && Verify(param, raw);
                    }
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
