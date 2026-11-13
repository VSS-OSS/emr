using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetBusinessBO.EmrFlow.Ev;
using EMR.GetManager.GetBusinessBO.EmrFlow.V;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrFlowController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrFlowFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrFlowFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_FLOW>> result = new ApiResultObject<List<EMR_FLOW>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrFlowGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_FLOW> resultData = managerContainer.Run<List<EMR_FLOW>>();
                    result = PackResult<List<EMR_FLOW>>(resultData);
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
        [ApiParamFilter(typeof(ApiParam<EmrFlowViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<EmrFlowViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_EMR_FLOW>> result = new ApiResultObject<List<V_EMR_FLOW>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrFlowGetManager), "GetView", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<V_EMR_FLOW> resultData = managerContainer.Run<List<V_EMR_FLOW>>();
                    result = PackResult<List<V_EMR_FLOW>>(resultData);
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
