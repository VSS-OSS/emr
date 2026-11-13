using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetBusinessBO.EmrSignerFlow.Ev;
using EMR.GetManager.GetBusinessBO.EmrSignerFlow.V;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrSignerFlowController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrSignerFlowFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrSignerFlowFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_SIGNER_FLOW>> result = new ApiResultObject<List<EMR_SIGNER_FLOW>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerFlowGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_SIGNER_FLOW> resultData = managerContainer.Run<List<EMR_SIGNER_FLOW>>();
                    result = PackResult<List<EMR_SIGNER_FLOW>>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrSignerFlowViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<EmrSignerFlowViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_EMR_SIGNER_FLOW>> result = new ApiResultObject<List<V_EMR_SIGNER_FLOW>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerFlowGetManager), "GetView", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<V_EMR_SIGNER_FLOW> resultData = managerContainer.Run<List<V_EMR_SIGNER_FLOW>>();
                    result = PackResult<List<V_EMR_SIGNER_FLOW>>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }        
    }
}
