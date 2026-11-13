using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.GetManager.GetBusinessBO.EmrSignerFlow.Ev;

namespace EMR.CheckBusiness.EmrSigner
{
    public class EmrSignerCheckVerifyConstraint
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool valid = true;
            try
            {
                EmrSignerFlowFilterQuery sFilter = new EmrSignerFlowFilterQuery();
                sFilter.SIGNER_ID = id;
                List<EMR_SIGNER_FLOW> exists = new GetManager.GetBusinessBO.GetBusinessBusiness().Get<List<EMR_SIGNER_FLOW>>(sFilter);
                if (exists != null && exists.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSignerFlow__TonTaiDuLieu);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        public static bool Verify(CommonParam param, List<long> ids)
        {
            bool valid = true;
            try
            {
                foreach (var id in ids)
                {
                    valid = valid && Verify(param, id);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
