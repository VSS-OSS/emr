using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using EMR.GetManager.GetEmrDocumentScanedBO.EmrDocumentScaned.Ev;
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
    public partial class EmrDocumentScanedController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrDocumentScanedFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrDocumentScanedFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_DOCUMENT_SCANED>> result = new ApiResultObject<List<EMR_DOCUMENT_SCANED>>(null);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentScanedGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_DOCUMENT_SCANED> resultData = managerContainer.Run<List<EMR_DOCUMENT_SCANED>>();
                    result = PackResult<List<EMR_DOCUMENT_SCANED>>(resultData);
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
