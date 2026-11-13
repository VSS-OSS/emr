using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;
using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetEmrExamCategoryBO.EmrExamCategory.Ev;
using EMR.GetManager.Manager;
using EMR.BusinessManager.Manager;
using EMR.SDO;
using Inventec.Backend.MANAGER;

namespace EMR.API.Controllers
{
    public partial class EmrExamCategoryController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_EXAM_CATEGORY> param)
        {
            try
            {
                ApiResultObject<EMR_EXAM_CATEGORY> result = new ApiResultObject<EMR_EXAM_CATEGORY>(null);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrExamCategoryManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_EXAM_CATEGORY resultData = managerContainer.Run<EMR_EXAM_CATEGORY>();
                    result = PackResult<EMR_EXAM_CATEGORY>(resultData);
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
        public ApiResult Update(ApiParam<EMR_EXAM_CATEGORY> param)
        {
            try
            {
                ApiResultObject<EMR_EXAM_CATEGORY> result = new ApiResultObject<EMR_EXAM_CATEGORY>(null);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrExamCategoryManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_EXAM_CATEGORY resultData = managerContainer.Run<EMR_EXAM_CATEGORY>();
                    result = PackResult<EMR_EXAM_CATEGORY>(resultData);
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
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    EMR_EXAM_CATEGORY data = new EMR_EXAM_CATEGORY();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrExamCategoryManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
                    bool resultData = managerContainer.Run<bool>();
                    result = PackResult<bool>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_EXAM_CATEGORY> param)
        {
            try
            {
                ApiResultObject<EMR_EXAM_CATEGORY> result = new ApiResultObject<EMR_EXAM_CATEGORY>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrExamCategoryManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_EXAM_CATEGORY resultData = managerContainer.Run<EMR_EXAM_CATEGORY>();
                    result = PackResult<EMR_EXAM_CATEGORY>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_EXAM_CATEGORY> param)
        {
            try
            {
                ApiResultObject<EMR_EXAM_CATEGORY> result = new ApiResultObject<EMR_EXAM_CATEGORY>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrExamCategoryManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_EXAM_CATEGORY resultData = managerContainer.Run<EMR_EXAM_CATEGORY>();
                    result = PackResult<EMR_EXAM_CATEGORY>(resultData);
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
        [ActionName("SaveAll")]
        public ApiResult SaveAll(ApiParam<EmrExamCategorySaveAllSDO> param)
        {
            try
            {
                ApiResultObject<EmrExamCategorySaveAllResultSDO> result = new ApiResultObject<EmrExamCategorySaveAllResultSDO>(null);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrExamCategoryManager), "SaveAll", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EmrExamCategorySaveAllResultSDO resultData = managerContainer.Run<EmrExamCategorySaveAllResultSDO>();
                    result = PackResult<EmrExamCategorySaveAllResultSDO>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}
