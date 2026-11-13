using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrSignerController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EmrSignerSDO> param)
        {
            try
            {
                ApiResultObject<EmrSignerSDO> result = new ApiResultObject<EmrSignerSDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EmrSignerSDO resultData = managerContainer.Run<EmrSignerSDO>();
                    result = PackResult<EmrSignerSDO>(resultData);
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
        public ApiResult Update(ApiParam<EmrSignerSDO> param)
        {
            try
            {
                ApiResultObject<EmrSignerSDO> result = new ApiResultObject<EmrSignerSDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EmrSignerSDO resultData = managerContainer.Run<EmrSignerSDO>();
                    result = PackResult<EmrSignerSDO>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_SIGNER> param)
        {
            try
            {
                ApiResultObject<EMR_SIGNER> result = new ApiResultObject<EMR_SIGNER>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGNER resultData = managerContainer.Run<EMR_SIGNER>();
                    result = PackResult<EMR_SIGNER>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_SIGNER> param)
        {
            try
            {
                ApiResultObject<EMR_SIGNER> result = new ApiResultObject<EMR_SIGNER>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGNER resultData = managerContainer.Run<EMR_SIGNER>();
                    result = PackResult<EMR_SIGNER>(resultData);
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
                    EMR_SIGNER data = new EMR_SIGNER();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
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
        [ActionName("CreateList")]
        public ApiResult CreateList(ApiParam<List<EmrSignerSDO>> param)
        {
            try
            {
                ApiResultObject<List<EmrSignerSDO>> result = new ApiResultObject<List<EmrSignerSDO>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EmrSignerSDO> resultData = managerContainer.Run<List<EmrSignerSDO>>();
                    result = PackResult<List<EmrSignerSDO>>(resultData);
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
        [ActionName("AutoUpdateSignImage")]
        public ApiResult AutoUpdateSignImage(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<EMR_SIGNER> result = new ApiResultObject<EMR_SIGNER>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    EMR_SIGNER data = new EMR_SIGNER();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerManager), "AutoUpdateSignImage", new object[] { param.CommonParam }, new object[] { data });
                    EMR_SIGNER resultData = managerContainer.Run<EMR_SIGNER>();
                    result = PackResult<EMR_SIGNER>(resultData);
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
