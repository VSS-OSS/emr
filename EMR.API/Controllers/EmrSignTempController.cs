using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using EMR.TDO;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrSignTempController : BaseApiController
    {

        [HttpPost]
        [ActionName("CreateBySdo")]
        public ApiResult CreateBySdo(ApiParam<EmrSignTempSDO> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN_TEMP> result = new ApiResultObject<EMR_SIGN_TEMP>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignTempManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGN_TEMP resultData = managerContainer.Run<EMR_SIGN_TEMP>();
                    result = PackResult<EMR_SIGN_TEMP>(resultData);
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
        [ActionName("UpdateBySdo")]
        public ApiResult UpdateBySdo(ApiParam<EmrSignTempSDO> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN_TEMP> result = new ApiResultObject<EMR_SIGN_TEMP>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignTempManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGN_TEMP resultData = managerContainer.Run<EMR_SIGN_TEMP>();
                    result = PackResult<EMR_SIGN_TEMP>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_SIGN_TEMP> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN_TEMP> result = new ApiResultObject<EMR_SIGN_TEMP>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignTempManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGN_TEMP resultData = managerContainer.Run<EMR_SIGN_TEMP>();
                    result = PackResult<EMR_SIGN_TEMP>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_SIGN_TEMP> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN_TEMP> result = new ApiResultObject<EMR_SIGN_TEMP>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignTempManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGN_TEMP resultData = managerContainer.Run<EMR_SIGN_TEMP>();
                    result = PackResult<EMR_SIGN_TEMP>(resultData);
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
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignTempManager), "Delete", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
