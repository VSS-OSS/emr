using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetPatientBO.EmrPatientCertificate.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrPatientCertificateController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrPatientCertificateFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrPatientCertificateFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_PATIENT_CERTIFICATE>> result = new ApiResultObject<List<EMR_PATIENT_CERTIFICATE>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrPatientCertificateGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_PATIENT_CERTIFICATE> resultData = managerContainer.Run<List<EMR_PATIENT_CERTIFICATE>>();
                    result = PackResult<List<EMR_PATIENT_CERTIFICATE>>(resultData);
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
