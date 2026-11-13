using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.ConfigManager;
using EMR.EFMODEL.DataModels;
using EMR.TDO;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrConfigController : BaseApiController
    {
        
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_CONFIG> param)
        {
            try
            {
                ApiResultObject<EMR_CONFIG> result = new ApiResultObject<EMR_CONFIG>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrConfigManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_CONFIG resultData = managerContainer.Run<EMR_CONFIG>();
                    result = PackResult<EMR_CONFIG>(resultData);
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
        public ApiResult Update(ApiParam<EMR_CONFIG> param)
        {
            try
            {
                ApiResultObject<EMR_CONFIG> result = new ApiResultObject<EMR_CONFIG>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrConfigManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_CONFIG resultData = managerContainer.Run<EMR_CONFIG>();
                    result = PackResult<EMR_CONFIG>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_CONFIG> param)
        {
            try
            {
                ApiResultObject<EMR_CONFIG> result = new ApiResultObject<EMR_CONFIG>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrConfigManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_CONFIG resultData = managerContainer.Run<EMR_CONFIG>();
                    result = PackResult<EMR_CONFIG>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_CONFIG> param)
        {
            try
            {
                ApiResultObject<EMR_CONFIG> result = new ApiResultObject<EMR_CONFIG>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrConfigManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_CONFIG resultData = managerContainer.Run<EMR_CONFIG>();
                    result = PackResult<EMR_CONFIG>(resultData);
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
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrConfigManager), "Delete", new object[] { param.CommonParam }, new object[] { param.ApiData });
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

        [HttpPost]
        [ActionName("ResetAll")]
        public ApiResult ResetAll()
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);

                ConfigReset mng = new ConfigReset();
                result = mng.ResetAll();
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("UpdateList")]
        public ApiResult UpdateList(ApiParam<List<EMR_CONFIG>> param)
        {
            try
            {
                ApiResultObject<List<EMR_CONFIG>> result = new ApiResultObject<List<EMR_CONFIG>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrConfigManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_CONFIG> resultData = managerContainer.Run<List<EMR_CONFIG>>();
                    result = PackResult<List<EMR_CONFIG>>(resultData);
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
