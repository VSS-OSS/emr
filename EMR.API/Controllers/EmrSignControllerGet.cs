using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.GetManager.GetDocumentBO.EmrSign.V;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrSignController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrSignFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrSignFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_SIGN>> result = new ApiResultObject<List<EMR_SIGN>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_SIGN> resultData = managerContainer.Run<List<EMR_SIGN>>();
                    result = PackResult<List<EMR_SIGN>>(resultData);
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
        [ApiParamFilter(typeof(ApiParam<EmrSignViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<EmrSignViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_EMR_SIGN>> result = new ApiResultObject<List<V_EMR_SIGN>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignGetManager), "GetView", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<V_EMR_SIGN> resultData = managerContainer.Run<List<V_EMR_SIGN>>();
                    result = PackResult<List<V_EMR_SIGN>>(resultData);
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
