using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrAttachment.Ev;
using EMR.GetManager.Manager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrAttachmentController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrAttachmentFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrAttachmentFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_ATTACHMENT>> result = new ApiResultObject<List<EMR_ATTACHMENT>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrAttachmentGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_ATTACHMENT> resultData = managerContainer.Run<List<EMR_ATTACHMENT>>();
                    result = PackResult<List<EMR_ATTACHMENT>>(resultData);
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
