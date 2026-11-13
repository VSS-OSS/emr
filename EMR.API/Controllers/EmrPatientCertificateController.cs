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
    public partial class EmrPatientCertificateController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_PATIENT_CERTIFICATE> param)
        {
            try
            {
                ApiResultObject<EMR_PATIENT_CERTIFICATE> result = new ApiResultObject<EMR_PATIENT_CERTIFICATE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrPatientCertificateManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_PATIENT_CERTIFICATE resultData = managerContainer.Run<EMR_PATIENT_CERTIFICATE>();
                    result = PackResult<EMR_PATIENT_CERTIFICATE>(resultData);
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
        public ApiResult Update(ApiParam<EMR_PATIENT_CERTIFICATE> param)
        {
            try
            {
                ApiResultObject<EMR_PATIENT_CERTIFICATE> result = new ApiResultObject<EMR_PATIENT_CERTIFICATE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrPatientCertificateManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_PATIENT_CERTIFICATE resultData = managerContainer.Run<EMR_PATIENT_CERTIFICATE>();
                    result = PackResult<EMR_PATIENT_CERTIFICATE>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_PATIENT_CERTIFICATE> param)
        {
            try
            {
                ApiResultObject<EMR_PATIENT_CERTIFICATE> result = new ApiResultObject<EMR_PATIENT_CERTIFICATE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrPatientCertificateManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_PATIENT_CERTIFICATE resultData = managerContainer.Run<EMR_PATIENT_CERTIFICATE>();
                    result = PackResult<EMR_PATIENT_CERTIFICATE>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_PATIENT_CERTIFICATE> param)
        {
            try
            {
                ApiResultObject<EMR_PATIENT_CERTIFICATE> result = new ApiResultObject<EMR_PATIENT_CERTIFICATE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrPatientCertificateManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_PATIENT_CERTIFICATE resultData = managerContainer.Run<EMR_PATIENT_CERTIFICATE>();
                    result = PackResult<EMR_PATIENT_CERTIFICATE>(resultData);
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
                    EMR_PATIENT_CERTIFICATE data = new EMR_PATIENT_CERTIFICATE();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrPatientCertificateManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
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
        [ActionName("Check")]
        public ApiResult Lock(ApiParam<EmrPatientCertificateCheckSDO> param)
        {
            try
            {
                ApiResultObject<EMR_PATIENT_CERTIFICATE> result = new ApiResultObject<EMR_PATIENT_CERTIFICATE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrPatientCertificateManager), "Check", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_PATIENT_CERTIFICATE resultData = managerContainer.Run<EMR_PATIENT_CERTIFICATE>();
                    result = PackResult<EMR_PATIENT_CERTIFICATE>(resultData);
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
        [ActionName("Register")]
        public ApiResult Lock(ApiParam<EmrPatientCertificateRegisterSDO> param)
        {
            try
            {
                ApiResultObject<EMR_PATIENT_CERTIFICATE> result = new ApiResultObject<EMR_PATIENT_CERTIFICATE>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrPatientCertificateManager), "Register", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_PATIENT_CERTIFICATE resultData = managerContainer.Run<EMR_PATIENT_CERTIFICATE>();
                    result = PackResult<EMR_PATIENT_CERTIFICATE>(resultData);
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
