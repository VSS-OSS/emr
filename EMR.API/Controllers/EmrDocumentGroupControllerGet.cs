using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrDocumentGroup.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrDocumentGroupController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrDocumentGroupFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrDocumentGroupFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_DOCUMENT_GROUP>> result = new ApiResultObject<List<EMR_DOCUMENT_GROUP>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentGroupGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_DOCUMENT_GROUP> resultData = managerContainer.Run<List<EMR_DOCUMENT_GROUP>>();
                    result = PackResult<List<EMR_DOCUMENT_GROUP>>(resultData);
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
