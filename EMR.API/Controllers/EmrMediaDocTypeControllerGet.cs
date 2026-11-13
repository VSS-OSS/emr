using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrMediaDocType.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrMediaDocTypeController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrMediaDocTypeFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrMediaDocTypeFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_MEDIA_DOC_TYPE>> result = new ApiResultObject<List<EMR_MEDIA_DOC_TYPE>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrMediaDocTypeGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_MEDIA_DOC_TYPE> resultData = managerContainer.Run<List<EMR_MEDIA_DOC_TYPE>>();
                    result = PackResult<List<EMR_MEDIA_DOC_TYPE>>(resultData);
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
