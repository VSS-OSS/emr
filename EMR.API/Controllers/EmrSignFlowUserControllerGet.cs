using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using EMR.GetManager.GetEmrSignFlowUserBO.EmrSignFlowUser.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Net;
using System.Net.Http;
using System.Collections.Generic;
using System.Web.Http;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace EMR.API.Controllers
{
    public partial class EmrSignFlowUserController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrSignFlowUserFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrSignFlowUserFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_SIGN_FLOW_USER>> result = new ApiResultObject<List<EMR_SIGN_FLOW_USER>>(null);
                if (param != null)
                {
                    EmrSignFlowUserGetManager mng = new EmrSignFlowUserGetManager(param.CommonParam);
                    List<EMR_SIGN_FLOW_USER> resultData = mng.Get<List<EMR_SIGN_FLOW_USER>>(param.ApiData);
                    result = PackResult<List<EMR_SIGN_FLOW_USER>>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

    }
}
