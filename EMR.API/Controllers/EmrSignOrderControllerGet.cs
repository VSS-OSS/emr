using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetSignTempBO.EmrSignOrder.Ev;
using EMR.GetManager.GetSignTempBO.EmrSignOrder.V;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrSignOrderController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrSignOrderFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrSignOrderFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_SIGN_ORDER>> result = new ApiResultObject<List<EMR_SIGN_ORDER>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignOrderGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_SIGN_ORDER> resultData = managerContainer.Run<List<EMR_SIGN_ORDER>>();
                    result = PackResult<List<EMR_SIGN_ORDER>>(resultData);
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
        [ApiParamFilter(typeof(ApiParam<EmrSignOrderViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<EmrSignOrderViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_EMR_SIGN_ORDER>> result = new ApiResultObject<List<V_EMR_SIGN_ORDER>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignOrderGetManager), "GetView", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<V_EMR_SIGN_ORDER> resultData = managerContainer.Run<List<V_EMR_SIGN_ORDER>>();
                    result = PackResult<List<V_EMR_SIGN_ORDER>>(resultData);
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
