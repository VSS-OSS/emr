using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;
using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetEmrSignFlowUserBO.EmrSignFlowUser.Ev;
using EMR.GetManager.Manager;
using EMR.BusinessManager.Manager;

namespace EMR.API.Controllers
{
    public partial class EmrSignFlowUserController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_SIGN_FLOW_USER> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN_FLOW_USER> result = new ApiResultObject<EMR_SIGN_FLOW_USER>(null);
                if (param != null)
                {
                    EmrSignFlowUserManager mng = new EmrSignFlowUserManager(param.CommonParam);
                    //EMR_SIGN_FLOW_USER resultData = ChangeType<EMR_SIGN_FLOW_USER>(mng.Create(param.ApiData));
                    //result = PackResult<EMR_SIGN_FLOW_USER>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("Update")]
        public ApiResult Update(ApiParam<EMR_SIGN_FLOW_USER> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN_FLOW_USER> result = new ApiResultObject<EMR_SIGN_FLOW_USER>(null);
                if (param != null)
                {
                    EmrSignFlowUserManager mng = new EmrSignFlowUserManager(param.CommonParam);
                    //EMR_SIGN_FLOW_USER resultData = ChangeType<EMR_SIGN_FLOW_USER>((mng.Update(param.ApiData));
                    //result = PackResult<EMR_SIGN_FLOW_USER>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("Delete")]
        public ApiResult Delete(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    EmrSignFlowUserManager mng = new EmrSignFlowUserManager(param.CommonParam);
                    //bool resultData = ChangeType<bool>((mng.Delete(param.ApiData));
                    //result = PackResult<bool>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("Lock")]
        public ApiResult Lock(ApiParam<EMR_SIGN_FLOW_USER> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN_FLOW_USER> result = new ApiResultObject<EMR_SIGN_FLOW_USER>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    EmrSignFlowUserManager mng = new EmrSignFlowUserManager(param.CommonParam);
                    //EMR_SIGN_FLOW_USER resultData = ChangeType<EMR_SIGN_FLOW_USER>((mng.Lock(param.ApiData));
                    //result = PackResult<EMR_SIGN_FLOW_USER>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_SIGN_FLOW_USER> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN_FLOW_USER> result = new ApiResultObject<EMR_SIGN_FLOW_USER>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    EmrSignFlowUserManager mng = new EmrSignFlowUserManager(param.CommonParam);
                    //EMR_SIGN_FLOW_USER resultData = ChangeType<EMR_SIGN_FLOW_USER>((mng.Unlock(param.ApiData));
                    //result = PackResult<EMR_SIGN_FLOW_USER>(resultData);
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
