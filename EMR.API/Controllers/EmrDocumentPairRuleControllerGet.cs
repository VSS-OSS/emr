using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using EMR.GetManager.GetEmrDocumentPairRuleBO.EmrDocumentPairRule.Ev;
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
    public partial class EmrDocumentPairRuleController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrDocumentPairRuleFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrDocumentPairRuleFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_DOCUMENT_PAIR_RULE>> result = new ApiResultObject<List<EMR_DOCUMENT_PAIR_RULE>>(null);
                if (param != null)
                {
                    EmrDocumentPairRuleGetManager mng = new EmrDocumentPairRuleGetManager(param.CommonParam);
                    List<EMR_DOCUMENT_PAIR_RULE> resultData = mng.Get<List<EMR_DOCUMENT_PAIR_RULE>>(param.ApiData);
                    result = PackResult<List<EMR_DOCUMENT_PAIR_RULE>>(resultData);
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
