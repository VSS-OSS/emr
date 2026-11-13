using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrRelation.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrRelationController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrRelationFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrRelationFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_RELATION>> result = new ApiResultObject<List<EMR_RELATION>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRelationGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_RELATION> resultData = managerContainer.Run<List<EMR_RELATION>>();
                    result = PackResult<List<EMR_RELATION>>(resultData);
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
