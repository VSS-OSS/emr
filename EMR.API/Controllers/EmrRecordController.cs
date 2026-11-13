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
    public partial class EmrRecordController : BaseApiController
    {
        
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_RECORD> param)
        {
            try
            {
                ApiResultObject<EMR_RECORD> result = new ApiResultObject<EMR_RECORD>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRecordManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_RECORD resultData = managerContainer.Run<EMR_RECORD>();
                    result = PackResult<EMR_RECORD>(resultData);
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
        public ApiResult Update(ApiParam<EMR_RECORD> param)
        {
            try
            {
                ApiResultObject<EMR_RECORD> result = new ApiResultObject<EMR_RECORD>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRecordManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_RECORD resultData = managerContainer.Run<EMR_RECORD>();
                    result = PackResult<EMR_RECORD>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_RECORD> param)
        {
            try
            {
                ApiResultObject<EMR_RECORD> result = new ApiResultObject<EMR_RECORD>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRecordManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_RECORD resultData = managerContainer.Run<EMR_RECORD>();
                    result = PackResult<EMR_RECORD>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_RECORD> param)
        {
            try
            {
                ApiResultObject<EMR_RECORD> result = new ApiResultObject<EMR_RECORD>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRecordManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_RECORD resultData = managerContainer.Run<EMR_RECORD>();
                    result = PackResult<EMR_RECORD>(resultData);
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
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrRecordManager), "Delete", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
