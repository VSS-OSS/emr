using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using EMR.TDO;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrBusinessController : BaseApiController
    {
        
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_BUSINESS> param)
        {
            try
            {
                ApiResultObject<EMR_BUSINESS> result = new ApiResultObject<EMR_BUSINESS>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrBusinessManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_BUSINESS resultData = managerContainer.Run<EMR_BUSINESS>();
                    result = PackResult<EMR_BUSINESS>(resultData);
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
        public ApiResult Update(ApiParam<EMR_BUSINESS> param)
        {
            try
            {
                ApiResultObject<EMR_BUSINESS> result = new ApiResultObject<EMR_BUSINESS>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrBusinessManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_BUSINESS resultData = managerContainer.Run<EMR_BUSINESS>();
                    result = PackResult<EMR_BUSINESS>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_BUSINESS> param)
        {
            try
            {
                ApiResultObject<EMR_BUSINESS> result = new ApiResultObject<EMR_BUSINESS>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrBusinessManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_BUSINESS resultData = managerContainer.Run<EMR_BUSINESS>();
                    result = PackResult<EMR_BUSINESS>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_BUSINESS> param)
        {
            try
            {
                ApiResultObject<EMR_BUSINESS> result = new ApiResultObject<EMR_BUSINESS>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrBusinessManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_BUSINESS resultData = managerContainer.Run<EMR_BUSINESS>();
                    result = PackResult<EMR_BUSINESS>(resultData);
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
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrBusinessManager), "Delete", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
        [ActionName("DeleteList")]
        public ApiResult DeleteList(ApiParam<List<long>> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrBusinessManager), "Delete", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
        [ActionName("CreateBySdo")]
        public ApiResult CreateBySdo(ApiParam<EmrBusinessCreateSDO> param)
        {
            try
            {
                ApiResultObject<EMR_BUSINESS> result = new ApiResultObject<EMR_BUSINESS>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrBusinessManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_BUSINESS resultData = managerContainer.Run<EMR_BUSINESS>();
                    result = PackResult<EMR_BUSINESS>(resultData);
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
