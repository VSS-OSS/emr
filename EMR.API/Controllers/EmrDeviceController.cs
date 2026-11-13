using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrDeviceController : BaseApiController
    {
        [HttpPost]
        [ActionName("Register")]
        public ApiResult Register(ApiParam<EmrDeviceSDO> param)
        {
            try
            {
                LogSystem.Debug("Device Register. \n" + LogUtil.TraceData("Input", param));
                ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDeviceManager), "Register", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    bool resultData = managerContainer.Run<bool>();
                    result = PackResult<bool>(resultData);
                }
                LogSystem.Debug("Device Register. \n" + LogUtil.TraceData("Output", result));
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("Remove")]
        public ApiResult Remove(ApiParam<EmrDeviceSDO> param)
        {
            try
            {
                LogSystem.Debug("Device Remove. \n" + LogUtil.TraceData("Input", param));
                ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDeviceManager), "Remove", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    bool resultData = managerContainer.Run<bool>();
                    result = PackResult<bool>(resultData);
                }
                LogSystem.Debug("Device Remove. \n" + LogUtil.TraceData("Output", result));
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
        public ApiResult Lock(ApiParam<EMR_DEVICE> param)
        {
            try
            {
                ApiResultObject<EMR_DEVICE> result = new ApiResultObject<EMR_DEVICE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDeviceManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DEVICE resultData = managerContainer.Run<EMR_DEVICE>();
                    result = PackResult<EMR_DEVICE>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_DEVICE> param)
        {
            try
            {
                ApiResultObject<EMR_DEVICE> result = new ApiResultObject<EMR_DEVICE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDeviceManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DEVICE resultData = managerContainer.Run<EMR_DEVICE>();
                    result = PackResult<EMR_DEVICE>(resultData);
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
