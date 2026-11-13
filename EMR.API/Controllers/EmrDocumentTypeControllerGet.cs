using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrDocumentType.Ev;
using EMR.GetManager.Manager;
using EMR.TDO;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrDocumentTypeController : BaseApiController
    {
        [HttpGet]
        [AllowAnonymous]
        [ActionName("GetAll")]
        public ApiResult GetAll()
        {
            try
            {
                if (this.commonParam == null) this.commonParam = new CommonParam();
                ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentTypeGetManager), "GetAll", new object[] { this.commonParam }, new object[] { new EmrDocumentTypeFilterQuery() });
                List<DocumentTypeTDO> resultData = managerContainer.Run<List<DocumentTypeTDO>>();
                ApiResultObject<List<DocumentTypeTDO>> result = PackResult<List<DocumentTypeTDO>>(resultData);
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrDocumentTypeFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrDocumentTypeFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_DOCUMENT_TYPE>> result = new ApiResultObject<List<EMR_DOCUMENT_TYPE>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentTypeGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_DOCUMENT_TYPE> resultData = managerContainer.Run<List<EMR_DOCUMENT_TYPE>>();
                    result = PackResult<List<EMR_DOCUMENT_TYPE>>(resultData);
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
