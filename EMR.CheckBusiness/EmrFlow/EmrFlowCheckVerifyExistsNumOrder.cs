using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetBusinessBO.EmrFlow.Ev;
using EMR.UTILITY;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.CheckBusiness.EmrFlow
{
    public class EmrFlowCheckVerifyExistsNumOrder
    {
        public static bool Verify(CommonParam param, long NumOrder, long businessId, long? id)
        {
            bool result = true;
            try
            {
                EmrFlowFilterQuery filter = new EmrFlowFilterQuery();
                filter.BUSINESS_ID = businessId;
                filter.NUM_ORDER__EQUAL = NumOrder;
                filter.ID__NOT_EQUAL = id;
                List<EMR_FLOW> exists = new GetManager.GetBusinessBO.GetBusinessBusiness().Get<List<EMR_FLOW>>(filter);
                if (exists != null && exists.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrFlow__TonTaiThuTuKy );
                    return false;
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
