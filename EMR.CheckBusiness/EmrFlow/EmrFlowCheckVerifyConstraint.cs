using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.GetManager.GetBusinessBO.EmrSignerFlow.Ev;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;

namespace EMR.CheckBusiness.EmrFlow
{
    public class EmrFlowCheckVerifyConstraint
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool valid = true;
            try
            {
                EmrSignerFlowFilterQuery sFFilter = new EmrSignerFlowFilterQuery();
                sFFilter.FLOW_ID = id;
                List<EMR_SIGNER_FLOW> exists = new GetManager.GetBusinessBO.GetBusinessBusiness().Get<List<EMR_SIGNER_FLOW>>(sFFilter);
                if (exists != null && exists.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSignerFlow__TonTaiDuLieu);
                    return false;
                }

                EmrSignFilterQuery sFilter = new EmrSignFilterQuery();
                sFilter.FLOW_ID = id;
                List<EMR_SIGN> existSs = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(sFilter);
                if (existSs != null && existSs.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__TonTaiDuLieu);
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
                EmrSignerFlowFilterQuery sFFilter = new EmrSignerFlowFilterQuery();
                sFFilter.FLOW_IDs = ids;
                List<EMR_SIGNER_FLOW> exists = new GetManager.GetBusinessBO.GetBusinessBusiness().Get<List<EMR_SIGNER_FLOW>>(sFFilter);
                if (exists != null && exists.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSignerFlow__TonTaiDuLieu);
                    return false;
                }

                EmrSignFilterQuery sFilter = new EmrSignFilterQuery();
                sFilter.FLOW_IDs = ids;
                List<EMR_SIGN> existSs = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(sFilter);
                if (existSs != null && existSs.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__TonTaiDuLieu);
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
    }
}
