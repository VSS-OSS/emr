using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.GetManager.GetSignTempBO.EmrSignTemp.Ev;
using EMR.GetManager.Manager;
using EMR.SDO;
using EMR.TDO;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrSignTempController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrSignTempFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrSignTempFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_SIGN_TEMP>> result = new ApiResultObject<List<EMR_SIGN_TEMP>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignTempGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_SIGN_TEMP> resultData = managerContainer.Run<List<EMR_SIGN_TEMP>>();
                    result = PackResult<List<EMR_SIGN_TEMP>>(resultData);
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
