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
    public partial class EmrSignerFlowController : BaseApiController
    {
        
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_SIGNER_FLOW> param)
        {
            try
            {
                ApiResultObject<EMR_SIGNER_FLOW> result = new ApiResultObject<EMR_SIGNER_FLOW>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerFlowManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGNER_FLOW resultData = managerContainer.Run<EMR_SIGNER_FLOW>();
                    result = PackResult<EMR_SIGNER_FLOW>(resultData);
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
        public ApiResult Update(ApiParam<EMR_SIGNER_FLOW> param)
        {
            try
            {
                ApiResultObject<EMR_SIGNER_FLOW> result = new ApiResultObject<EMR_SIGNER_FLOW>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerFlowManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGNER_FLOW resultData = managerContainer.Run<EMR_SIGNER_FLOW>();
                    result = PackResult<EMR_SIGNER_FLOW>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_SIGNER_FLOW> param)
        {
            try
            {
                ApiResultObject<EMR_SIGNER_FLOW> result = new ApiResultObject<EMR_SIGNER_FLOW>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerFlowManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGNER_FLOW resultData = managerContainer.Run<EMR_SIGNER_FLOW>();
                    result = PackResult<EMR_SIGNER_FLOW>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_SIGNER_FLOW> param)
        {
            try
            {
                ApiResultObject<EMR_SIGNER_FLOW> result = new ApiResultObject<EMR_SIGNER_FLOW>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerFlowManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGNER_FLOW resultData = managerContainer.Run<EMR_SIGNER_FLOW>();
                    result = PackResult<EMR_SIGNER_FLOW>(resultData);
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
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerFlowManager), "Delete", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
        public ApiResult CreateList(ApiParam<List<EMR_SIGNER_FLOW>> param)
        {
            try
            {
                ApiResultObject<List<EMR_SIGNER_FLOW>> result = new ApiResultObject<List<EMR_SIGNER_FLOW>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerFlowManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_SIGNER_FLOW> resultData = managerContainer.Run<List<EMR_SIGNER_FLOW>>();
                    result = PackResult<List<EMR_SIGNER_FLOW>>(resultData);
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
        [ActionName("UpdateList")]
        public ApiResult UpdateList(ApiParam<List<EMR_SIGNER_FLOW>> param)
        {
            try
            {
                ApiResultObject<List<EMR_SIGNER_FLOW>> result = new ApiResultObject<List<EMR_SIGNER_FLOW>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerFlowManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_SIGNER_FLOW> resultData = managerContainer.Run<List<EMR_SIGNER_FLOW>>();
                    result = PackResult<List<EMR_SIGNER_FLOW>>(resultData);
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
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignerFlowManager), "Delete", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
