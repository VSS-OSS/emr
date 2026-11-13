using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetTreatmentBO.EmrViewer.Ev;
using EMR.GetManager.GetTreatmentBO.EmrViewer.V;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrViewerController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrViewerFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrViewerFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_VIEWER>> result = new ApiResultObject<List<EMR_VIEWER>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrViewerGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_VIEWER> resultData = managerContainer.Run<List<EMR_VIEWER>>();
                    result = PackResult<List<EMR_VIEWER>>(resultData);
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
        [ApiParamFilter(typeof(ApiParam<EmrViewerViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<EmrViewerViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_EMR_VIEWER>> result = new ApiResultObject<List<V_EMR_VIEWER>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrViewerGetManager), "GetView", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<V_EMR_VIEWER> resultData = managerContainer.Run<List<V_EMR_VIEWER>>();
                    result = PackResult<List<V_EMR_VIEWER>>(resultData);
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
