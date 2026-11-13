using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetSignerBO.EmrSigner.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrSignerController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrSignerFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrSignerFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_SIGNER>> result = new ApiResultObject<List<EMR_SIGNER>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_SIGNER> resultData = managerContainer.Run<List<EMR_SIGNER>>();
                    result = PackResult<List<EMR_SIGNER>>(resultData);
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
