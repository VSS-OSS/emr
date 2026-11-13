using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetRecordBO.EmrRecordData.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrRecordDataController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrRecordDataFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrRecordDataFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_RECORD_DATA>> result = new ApiResultObject<List<EMR_RECORD_DATA>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRecordDataGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_RECORD_DATA> resultData = managerContainer.Run<List<EMR_RECORD_DATA>>();
                    result = PackResult<List<EMR_RECORD_DATA>>(resultData);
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
