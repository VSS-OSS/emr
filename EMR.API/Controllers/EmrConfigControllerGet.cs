using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetConfigBO.EmrConfig.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrConfigController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrConfigFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrConfigFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_CONFIG>> result = new ApiResultObject<List<EMR_CONFIG>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrConfigGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_CONFIG> resultData = managerContainer.Run<List<EMR_CONFIG>>();
                    result = PackResult<List<EMR_CONFIG>>(resultData);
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
