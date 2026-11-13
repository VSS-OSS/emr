using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrVersion.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrVersionController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrVersionFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrVersionFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_VERSION>> result = new ApiResultObject<List<EMR_VERSION>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrVersionGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_VERSION> resultData = managerContainer.Run<List<EMR_VERSION>>();
                    result = PackResult<List<EMR_VERSION>>(resultData);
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
