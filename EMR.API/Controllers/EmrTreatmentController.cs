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
    public partial class EmrTreatmentController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_TREATMENT> param)
        {
            try
            {
                ApiResultObject<EMR_TREATMENT> result = new ApiResultObject<EMR_TREATMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrTreatmentManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_TREATMENT resultData = managerContainer.Run<EMR_TREATMENT>();
                    result = PackResult<EMR_TREATMENT>(resultData);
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
        [ActionName("CreateOrUpdate")]
        public ApiResult CreateOrUpdate(ApiParam<EMR_TREATMENT> param)
        {
            try
            {
                ApiResultObject<EMR_TREATMENT> result = new ApiResultObject<EMR_TREATMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrTreatmentManager), "CreateOrUpdate", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_TREATMENT resultData = managerContainer.Run<EMR_TREATMENT>();
                    result = PackResult<EMR_TREATMENT>(resultData);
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
        public ApiResult Update(ApiParam<EMR_TREATMENT> param)
        {
            try
            {
                ApiResultObject<EMR_TREATMENT> result = new ApiResultObject<EMR_TREATMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrTreatmentManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_TREATMENT resultData = managerContainer.Run<EMR_TREATMENT>();
                    result = PackResult<EMR_TREATMENT>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_TREATMENT> param)
        {
            try
            {
                ApiResultObject<EMR_TREATMENT> result = new ApiResultObject<EMR_TREATMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrTreatmentManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_TREATMENT resultData = managerContainer.Run<EMR_TREATMENT>();
                    result = PackResult<EMR_TREATMENT>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_TREATMENT> param)
        {
            try
            {
                ApiResultObject<EMR_TREATMENT> result = new ApiResultObject<EMR_TREATMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrTreatmentManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_TREATMENT resultData = managerContainer.Run<EMR_TREATMENT>();
                    result = PackResult<EMR_TREATMENT>(resultData);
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
                    EMR_TREATMENT data = new EMR_TREATMENT();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrTreatmentManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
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
        [ActionName("CheckViewer")]
        public ApiResult CheckViewer(ApiParam<TreatmentCheckViewerSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrTreatmentManager), "CheckViewer", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
        [ActionName("UnapproveSign")]
        public ApiResult UnapproveSign(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrTreatmentManager), "UnapproveSign", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
        [ActionName("ApproveSign")]
        public ApiResult ApproveSign(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrTreatmentManager), "ApproveSign", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
