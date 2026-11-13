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
    public partial class EmrViewerController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_VIEWER> param)
        {
            try
            {
                ApiResultObject<EMR_VIEWER> result = new ApiResultObject<EMR_VIEWER>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrViewerManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_VIEWER resultData = managerContainer.Run<EMR_VIEWER>();
                    result = PackResult<EMR_VIEWER>(resultData);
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
        public ApiResult CreateList(ApiParam<List<EMR_VIEWER>> param)
        {
            try
            {
                ApiResultObject<List<EMR_VIEWER>> result = new ApiResultObject<List<EMR_VIEWER>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrViewerManager), "CreateT", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_VIEWER> resultData = managerContainer.Run<List<EMR_VIEWER>>();
                    result = PackResult<List<EMR_VIEWER>>(resultData);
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
        public ApiResult Update(ApiParam<EMR_VIEWER> param)
        {
            try
            {
                ApiResultObject<EMR_VIEWER> result = new ApiResultObject<EMR_VIEWER>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrViewerManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_VIEWER resultData = managerContainer.Run<EMR_VIEWER>();
                    result = PackResult<EMR_VIEWER>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_VIEWER> param)
        {
            try
            {
                ApiResultObject<EMR_VIEWER> result = new ApiResultObject<EMR_VIEWER>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrViewerManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_VIEWER resultData = managerContainer.Run<EMR_VIEWER>();
                    result = PackResult<EMR_VIEWER>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_VIEWER> param)
        {
            try
            {
                ApiResultObject<EMR_VIEWER> result = new ApiResultObject<EMR_VIEWER>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrViewerManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_VIEWER resultData = managerContainer.Run<EMR_VIEWER>();
                    result = PackResult<EMR_VIEWER>(resultData);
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
                    EMR_VIEWER data = new EMR_VIEWER();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrViewerManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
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
        [ActionName("Approve")]
        public ApiResult Approve(ApiParam<EMR_VIEWER> param)
        {
            try
            {
                ApiResultObject<EMR_VIEWER> result = new ApiResultObject<EMR_VIEWER>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrViewerManager), "Approve", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_VIEWER resultData = managerContainer.Run<EMR_VIEWER>();
                    result = PackResult<EMR_VIEWER>(resultData);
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
        [ActionName("Reject")]
        public ApiResult Reject(ApiParam<EMR_VIEWER> param)
        {
            try
            {
                ApiResultObject<EMR_VIEWER> result = new ApiResultObject<EMR_VIEWER>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrViewerManager), "Reject", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_VIEWER resultData = managerContainer.Run<EMR_VIEWER>();
                    result = PackResult<EMR_VIEWER>(resultData);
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
