using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;
using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.BusinessManager.Manager;
using Inventec.Backend.MANAGER;

namespace EMR.API.Controllers
{
    public partial class EmrDocumentScanedController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_DOCUMENT_SCANED> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_SCANED> result = new ApiResultObject<EMR_DOCUMENT_SCANED>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentScanedManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_SCANED resultData = managerContainer.Run<EMR_DOCUMENT_SCANED>();
                    result = PackResult<EMR_DOCUMENT_SCANED>(resultData);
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
        public ApiResult Update(ApiParam<EMR_DOCUMENT_SCANED> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_SCANED> result = new ApiResultObject<EMR_DOCUMENT_SCANED>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentScanedManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_SCANED resultData = managerContainer.Run<EMR_DOCUMENT_SCANED>();
                    result = PackResult<EMR_DOCUMENT_SCANED>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_DOCUMENT_SCANED> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_SCANED> result = new ApiResultObject<EMR_DOCUMENT_SCANED>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentScanedManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_SCANED resultData = managerContainer.Run<EMR_DOCUMENT_SCANED>();
                    result = PackResult<EMR_DOCUMENT_SCANED>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_DOCUMENT_SCANED> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT_SCANED> result = new ApiResultObject<EMR_DOCUMENT_SCANED>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentScanedManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT_SCANED resultData = managerContainer.Run<EMR_DOCUMENT_SCANED>();
                    result = PackResult<EMR_DOCUMENT_SCANED>(resultData);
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
                    EMR_DOCUMENT_SCANED data = new EMR_DOCUMENT_SCANED();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentScanedManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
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
        [ActionName("ScanByTreatment")]
        public ApiResult ScanByTreatment(ApiParam<string> param)
        {
            try
            {
                ApiResultObject<List<EMR_DOCUMENT_SCANED>> result = new ApiResultObject<List<EMR_DOCUMENT_SCANED>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentScanedManager), "Scan", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_DOCUMENT_SCANED> resultData = managerContainer.Run<List<EMR_DOCUMENT_SCANED>>();
                    result = PackResult<List<EMR_DOCUMENT_SCANED>>(resultData);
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
