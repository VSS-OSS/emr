using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrSignerAuthToken.Ev;
using EMR.GetManager.GetSignerBO.EmrSigner.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrSignerAuthTokenController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrSignerAuthTokenFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrSignerAuthTokenFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_SIGNER_AUTH_TOKEN>> result = new ApiResultObject<List<EMR_SIGNER_AUTH_TOKEN>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerAuthTokenGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_SIGNER_AUTH_TOKEN> resultData = managerContainer.Run<List<EMR_SIGNER_AUTH_TOKEN>>();
                    result = PackResult<List<EMR_SIGNER_AUTH_TOKEN>>(resultData);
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
