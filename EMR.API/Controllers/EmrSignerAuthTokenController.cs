using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrSignerAuthTokenController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_SIGNER_AUTH_TOKEN> param)
        {
            try
            {
                ApiResultObject<EMR_SIGNER_AUTH_TOKEN> result = new ApiResultObject<EMR_SIGNER_AUTH_TOKEN>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerAuthTokenManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGNER_AUTH_TOKEN resultData = managerContainer.Run<EMR_SIGNER_AUTH_TOKEN>();
                    result = PackResult<EMR_SIGNER_AUTH_TOKEN>(resultData);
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
        public ApiResult Update(ApiParam<EMR_SIGNER_AUTH_TOKEN> param)
        {
            try
            {
                ApiResultObject<EMR_SIGNER_AUTH_TOKEN> result = new ApiResultObject<EMR_SIGNER_AUTH_TOKEN>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerAuthTokenManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGNER_AUTH_TOKEN resultData = managerContainer.Run<EMR_SIGNER_AUTH_TOKEN>();
                    result = PackResult<EMR_SIGNER_AUTH_TOKEN>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_SIGNER_AUTH_TOKEN> param)
        {
            try
            {
                ApiResultObject<EMR_SIGNER_AUTH_TOKEN> result = new ApiResultObject<EMR_SIGNER_AUTH_TOKEN>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerAuthTokenManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGNER_AUTH_TOKEN resultData = managerContainer.Run<EMR_SIGNER_AUTH_TOKEN>();
                    result = PackResult<EMR_SIGNER_AUTH_TOKEN>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_SIGNER_AUTH_TOKEN> param)
        {
            try
            {
                ApiResultObject<EMR_SIGNER_AUTH_TOKEN> result = new ApiResultObject<EMR_SIGNER_AUTH_TOKEN>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerAuthTokenManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGNER_AUTH_TOKEN resultData = managerContainer.Run<EMR_SIGNER_AUTH_TOKEN>();
                    result = PackResult<EMR_SIGNER_AUTH_TOKEN>(resultData);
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
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerAuthTokenManager), "Delete", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
