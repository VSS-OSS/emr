using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;
using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetEmrDocumentPairRuleBO.EmrDocumentPairRule.Ev;
using EMR.GetManager.Manager;
using EMR.BusinessManager.Manager;
using Inventec.Backend.MANAGER;

namespace EMR.API.Controllers
{
    public partial class EmrDocumentPairRuleController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_DOCUMENT_PAIR_RULE> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_PAIR_RULE> result = new ApiResultObject<EMR_DOCUMENT_PAIR_RULE>(null);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentPairRuleManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_PAIR_RULE resultData = managerContainer.Run<EMR_DOCUMENT_PAIR_RULE>();
                    result = PackResult<EMR_DOCUMENT_PAIR_RULE>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("Update")]
        public ApiResult Update(ApiParam<EMR_DOCUMENT_PAIR_RULE> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_PAIR_RULE> result = new ApiResultObject<EMR_DOCUMENT_PAIR_RULE>(null);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentPairRuleManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_PAIR_RULE resultData = managerContainer.Run<EMR_DOCUMENT_PAIR_RULE>();
                    result = PackResult<EMR_DOCUMENT_PAIR_RULE>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("Delete")]
        public ApiResult Delete(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    EMR_DOCUMENT_PAIR_RULE data = new EMR_DOCUMENT_PAIR_RULE();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentPairRuleManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
                    bool resultData = managerContainer.Run<bool>();
                    result = PackResult<bool>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("Lock")]
        public ApiResult Lock(ApiParam<EMR_DOCUMENT_PAIR_RULE> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_PAIR_RULE> result = new ApiResultObject<EMR_DOCUMENT_PAIR_RULE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentPairRuleManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_PAIR_RULE resultData = managerContainer.Run<EMR_DOCUMENT_PAIR_RULE>();
                    result = PackResult<EMR_DOCUMENT_PAIR_RULE>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("Unlock")]
        public ApiResult Unlock(ApiParam<EMR_DOCUMENT_PAIR_RULE> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_PAIR_RULE> result = new ApiResultObject<EMR_DOCUMENT_PAIR_RULE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentPairRuleManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_PAIR_RULE resultData = managerContainer.Run<EMR_DOCUMENT_PAIR_RULE>();
                    result = PackResult<EMR_DOCUMENT_PAIR_RULE>(resultData);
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
