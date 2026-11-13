using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using EMR.GetManager.GetEmrExamCategoryBO.EmrExamCategory.Ev;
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
    public partial class EmrExamCategoryController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrExamCategoryFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrExamCategoryFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_EXAM_CATEGORY>> result = new ApiResultObject<List<EMR_EXAM_CATEGORY>>(null);
                if (param != null)
                {
                    EmrExamCategoryGetManager mng = new EmrExamCategoryGetManager(param.CommonParam);
                    List<EMR_EXAM_CATEGORY> resultData = mng.Get<List<EMR_EXAM_CATEGORY>>(param.ApiData);
                    result = PackResult<List<EMR_EXAM_CATEGORY>>(resultData);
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
