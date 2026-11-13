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
    public partial class EmrMediaDocTypeController : BaseApiController
    {        
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_MEDIA_DOC_TYPE> param)
        {
            try
            {
                ApiResultObject<EMR_MEDIA_DOC_TYPE> result = new ApiResultObject<EMR_MEDIA_DOC_TYPE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrMediaDocTypeManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_MEDIA_DOC_TYPE resultData = managerContainer.Run<EMR_MEDIA_DOC_TYPE>();
                    result = PackResult<EMR_MEDIA_DOC_TYPE>(resultData);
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
        public ApiResult Update(ApiParam<EMR_MEDIA_DOC_TYPE> param)
        {
            try
            {
                ApiResultObject<EMR_MEDIA_DOC_TYPE> result = new ApiResultObject<EMR_MEDIA_DOC_TYPE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrMediaDocTypeManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_MEDIA_DOC_TYPE resultData = managerContainer.Run<EMR_MEDIA_DOC_TYPE>();
                    result = PackResult<EMR_MEDIA_DOC_TYPE>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_MEDIA_DOC_TYPE> param)
        {
            try
            {
                ApiResultObject<EMR_MEDIA_DOC_TYPE> result = new ApiResultObject<EMR_MEDIA_DOC_TYPE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrMediaDocTypeManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_MEDIA_DOC_TYPE resultData = managerContainer.Run<EMR_MEDIA_DOC_TYPE>();
                    result = PackResult<EMR_MEDIA_DOC_TYPE>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_MEDIA_DOC_TYPE> param)
        {
            try
            {
                ApiResultObject<EMR_MEDIA_DOC_TYPE> result = new ApiResultObject<EMR_MEDIA_DOC_TYPE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrMediaDocTypeManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_MEDIA_DOC_TYPE resultData = managerContainer.Run<EMR_MEDIA_DOC_TYPE>();
                    result = PackResult<EMR_MEDIA_DOC_TYPE>(resultData);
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
                    EMR_MEDIA_DOC_TYPE data = new EMR_MEDIA_DOC_TYPE();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrMediaDocTypeManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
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
