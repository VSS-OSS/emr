using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetBusinessBO.EmrBusiness.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrBusinessController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrBusinessFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrBusinessFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_BUSINESS>> result = new ApiResultObject<List<EMR_BUSINESS>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrBusinessGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_BUSINESS> resultData = managerContainer.Run<List<EMR_BUSINESS>>();
                    result = PackResult<List<EMR_BUSINESS>>(resultData);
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
