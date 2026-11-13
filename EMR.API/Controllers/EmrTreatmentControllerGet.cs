using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetTreatmentBO.EmrTreatment.Ev;
using EMR.GetManager.GetTreatmentBO.EmrTreatment.V;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrTreatmentController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrTreatmentFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrTreatmentFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_TREATMENT>> result = new ApiResultObject<List<EMR_TREATMENT>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrTreatmentGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_TREATMENT> resultData = managerContainer.Run<List<EMR_TREATMENT>>();
                    result = PackResult<List<EMR_TREATMENT>>(resultData);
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
        [ApiParamFilter(typeof(ApiParam<EmrTreatmentViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<EmrTreatmentViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_EMR_TREATMENT>> result = new ApiResultObject<List<V_EMR_TREATMENT>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrTreatmentGetManager), "GetView", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<V_EMR_TREATMENT> resultData = managerContainer.Run<List<V_EMR_TREATMENT>>();
                    result = PackResult<List<V_EMR_TREATMENT>>(resultData);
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
