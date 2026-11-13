using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetRecordBO.EmrRecord.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrRecordController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrRecordFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrRecordFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_RECORD>> result = new ApiResultObject<List<EMR_RECORD>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRecordGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_RECORD> resultData = managerContainer.Run<List<EMR_RECORD>>();
                    result = PackResult<List<EMR_RECORD>>(resultData);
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
