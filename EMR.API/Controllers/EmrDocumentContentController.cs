using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrDocumentContentController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_DOCUMENT_CONTENT> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_CONTENT> result = new ApiResultObject<EMR_DOCUMENT_CONTENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentContentManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_CONTENT resultData = managerContainer.Run<EMR_DOCUMENT_CONTENT>();
                    result = PackResult<EMR_DOCUMENT_CONTENT>(resultData);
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
        [ActionName("Update")]
        public ApiResult Update(ApiParam<EMR_DOCUMENT_CONTENT> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_CONTENT> result = new ApiResultObject<EMR_DOCUMENT_CONTENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentContentManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_CONTENT resultData = managerContainer.Run<EMR_DOCUMENT_CONTENT>();
                    result = PackResult<EMR_DOCUMENT_CONTENT>(resultData);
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
        [ActionName("Lock")]
        public ApiResult Lock(ApiParam<EMR_DOCUMENT_GROUP> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_GROUP> result = new ApiResultObject<EMR_DOCUMENT_GROUP>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentContentManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_GROUP resultData = managerContainer.Run<EMR_DOCUMENT_GROUP>();
                    result = PackResult<EMR_DOCUMENT_GROUP>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_DOCUMENT_GROUP> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_GROUP> result = new ApiResultObject<EMR_DOCUMENT_GROUP>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentContentManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_GROUP resultData = managerContainer.Run<EMR_DOCUMENT_GROUP>();
                    result = PackResult<EMR_DOCUMENT_GROUP>(resultData);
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
        [ActionName("Delete")]
        public ApiResult Delete(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    EMR_DOCUMENT_CONTENT data = new EMR_DOCUMENT_CONTENT();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentContentManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
                    bool resultData = managerContainer.Run<bool>();
                    result = PackResult<bool>(resultData);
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
