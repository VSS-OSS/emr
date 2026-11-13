using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using EMR.TDO;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrRecordTypeController : BaseApiController
    {
        
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_RECORD_TYPE> param)
        {
            try
            {
                ApiResultObject<EMR_RECORD_TYPE> result = new ApiResultObject<EMR_RECORD_TYPE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRecordTypeManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_RECORD_TYPE resultData = managerContainer.Run<EMR_RECORD_TYPE>();
                    result = PackResult<EMR_RECORD_TYPE>(resultData);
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
        public ApiResult Update(ApiParam<EMR_RECORD_TYPE> param)
        {
            try
            {
                ApiResultObject<EMR_RECORD_TYPE> result = new ApiResultObject<EMR_RECORD_TYPE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRecordTypeManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_RECORD_TYPE resultData = managerContainer.Run<EMR_RECORD_TYPE>();
                    result = PackResult<EMR_RECORD_TYPE>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_RECORD_TYPE> param)
        {
            try
            {
                ApiResultObject<EMR_RECORD_TYPE> result = new ApiResultObject<EMR_RECORD_TYPE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRecordTypeManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_RECORD_TYPE resultData = managerContainer.Run<EMR_RECORD_TYPE>();
                    result = PackResult<EMR_RECORD_TYPE>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_RECORD_TYPE> param)
        {
            try
            {
                ApiResultObject<EMR_RECORD_TYPE> result = new ApiResultObject<EMR_RECORD_TYPE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRecordTypeManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_RECORD_TYPE resultData = managerContainer.Run<EMR_RECORD_TYPE>();
                    result = PackResult<EMR_RECORD_TYPE>(resultData);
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
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRecordTypeManager), "Delete", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
