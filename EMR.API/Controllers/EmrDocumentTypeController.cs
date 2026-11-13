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
    public partial class EmrDocumentTypeController : BaseApiController
    {        
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_DOCUMENT_TYPE> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_TYPE> result = new ApiResultObject<EMR_DOCUMENT_TYPE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentTypeManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_TYPE resultData = managerContainer.Run<EMR_DOCUMENT_TYPE>();
                    result = PackResult<EMR_DOCUMENT_TYPE>(resultData);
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
        public ApiResult Update(ApiParam<EMR_DOCUMENT_TYPE> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_TYPE> result = new ApiResultObject<EMR_DOCUMENT_TYPE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentTypeManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_TYPE resultData = managerContainer.Run<EMR_DOCUMENT_TYPE>();
                    result = PackResult<EMR_DOCUMENT_TYPE>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_DOCUMENT_TYPE> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_TYPE> result = new ApiResultObject<EMR_DOCUMENT_TYPE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentTypeManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_TYPE resultData = managerContainer.Run<EMR_DOCUMENT_TYPE>();
                    result = PackResult<EMR_DOCUMENT_TYPE>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_DOCUMENT_TYPE> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_TYPE> result = new ApiResultObject<EMR_DOCUMENT_TYPE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentTypeManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_TYPE resultData = managerContainer.Run<EMR_DOCUMENT_TYPE>();
                    result = PackResult<EMR_DOCUMENT_TYPE>(resultData);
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
                    EMR_DOCUMENT_TYPE data = new EMR_DOCUMENT_TYPE();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentTypeManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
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
