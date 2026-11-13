using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetRecordBO.EmrRecordType.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrRecordTypeController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrRecordTypeFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrRecordTypeFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_RECORD_TYPE>> result = new ApiResultObject<List<EMR_RECORD_TYPE>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRecordTypeGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_RECORD_TYPE> resultData = managerContainer.Run<List<EMR_RECORD_TYPE>>();
                    result = PackResult<List<EMR_RECORD_TYPE>>(resultData);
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
