using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDeviceBO.EmrDevice.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrDeviceController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrDeviceFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrDeviceFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_DEVICE>> result = new ApiResultObject<List<EMR_DEVICE>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDeviceGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_DEVICE> resultData = managerContainer.Run<List<EMR_DEVICE>>();
                    result = PackResult<List<EMR_DEVICE>>(resultData);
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
