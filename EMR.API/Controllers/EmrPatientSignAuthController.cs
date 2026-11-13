using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetPatientBO.EmrPatientSignAuth.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrPatientSignAuthControllerGet : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrPatientSignAuthFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrPatientSignAuthFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_PATIENT_SIGN_AUTH>> result = new ApiResultObject<List<EMR_PATIENT_SIGN_AUTH>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrPatientSignAuthGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_PATIENT_SIGN_AUTH> resultData = managerContainer.Run<List<EMR_PATIENT_SIGN_AUTH>>();
                    result = PackResult<List<EMR_PATIENT_SIGN_AUTH>>(resultData);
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