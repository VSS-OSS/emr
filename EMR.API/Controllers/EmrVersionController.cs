using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrVersionController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_VERSION> param)
        {
            try
            {
                ApiResultObject<EMR_VERSION> result = new ApiResultObject<EMR_VERSION>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrVersionManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_VERSION resultData = managerContainer.Run<EMR_VERSION>();
                    result = PackResult<EMR_VERSION>(resultData);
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
        public ApiResult Update(ApiParam<EMR_VERSION> param)
        {
            try
            {
                ApiResultObject<EMR_VERSION> result = new ApiResultObject<EMR_VERSION>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrVersionManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_VERSION resultData = managerContainer.Run<EMR_VERSION>();
                    result = PackResult<EMR_VERSION>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_VERSION> param)
        {
            try
            {
                ApiResultObject<EMR_VERSION> result = new ApiResultObject<EMR_VERSION>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrVersionManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_VERSION resultData = managerContainer.Run<EMR_VERSION>();
                    result = PackResult<EMR_VERSION>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_VERSION> param)
        {
            try
            {
                ApiResultObject<EMR_VERSION> result = new ApiResultObject<EMR_VERSION>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrVersionManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_VERSION resultData = managerContainer.Run<EMR_VERSION>();
                    result = PackResult<EMR_VERSION>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        //[HttpPost]
        //[ActionName("Delete")]
        //public ApiResult Delete(ApiParam<long> param)
        //{
        //    try
        //    {
        //        ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
        //        if (param != null)
        //        {
        //            if (param.CommonParam == null) param.CommonParam = new CommonParam();
        //            this.commonParam = param.CommonParam;
        //            EMR_VERSION data = new EMR_VERSION();
        //            data.ID = param.ApiData;
        //            ManagerContainer managerContainer = new ManagerContainer(typeof(EmrVersionManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
        //            bool resultData = managerContainer.Run<bool>();
        //            result = PackResult<bool>(resultData);
        //        }
        //        return new ApiResult(result, this.ActionContext);
        //    }
        //    catch (Exception ex)
        //    {
        //        Inventec.Common.Logging.LogSystem.Error(ex);
        //        return null;
        //    }
        //}
    }
}
