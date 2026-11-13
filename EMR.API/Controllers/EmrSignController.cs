using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrSignController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EMR_SIGN> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN> result = new ApiResultObject<EMR_SIGN>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGN resultData = managerContainer.Run<EMR_SIGN>();
                    result = PackResult<EMR_SIGN>(resultData);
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
        public ApiResult Update(ApiParam<EMR_SIGN> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN> result = new ApiResultObject<EMR_SIGN>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGN resultData = managerContainer.Run<EMR_SIGN>();
                    result = PackResult<EMR_SIGN>(resultData);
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
        [ActionName("UpdateSdo")]
        public ApiResult UpdateSdo(ApiParam<EmrSignUpdateSDO> param)
        {
            try
            {
                ApiResultObject<List<EMR_SIGN>> result = new ApiResultObject<List<EMR_SIGN>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "UpdateSdo", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_SIGN> resultData = managerContainer.Run<List<EMR_SIGN>>();
                    result = PackResult<List<EMR_SIGN>>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_SIGN> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN> result = new ApiResultObject<EMR_SIGN>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGN resultData = managerContainer.Run<EMR_SIGN>();
                    result = PackResult<EMR_SIGN>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_SIGN> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN> result = new ApiResultObject<EMR_SIGN>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGN resultData = managerContainer.Run<EMR_SIGN>();
                    result = PackResult<EMR_SIGN>(resultData);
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
        [ActionName("SignPdfHsm")]
        public ApiResult SignPdfHsm(ApiParam<EmrSignHsmSDO> param)
        {
            try
            {
                ApiResultObject<EmrSignResultSDO> result = new ApiResultObject<EmrSignResultSDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "SignPdf", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EmrSignResultSDO resultData = managerContainer.Run<EmrSignResultSDO>();
                    result = PackResult<EmrSignResultSDO>(resultData);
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
        [ActionName("SignPdfUsb")]
        public ApiResult SignPdfUsb(ApiParam<EmrSignUsbSDO> param)
        {
            try
            {
                ApiResultObject<EmrSignResultSDO> result = new ApiResultObject<EmrSignResultSDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "SignPdf", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EmrSignResultSDO resultData = managerContainer.Run<EmrSignResultSDO>();
                    result = PackResult<EmrSignResultSDO>(resultData);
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
        public ApiResult Reject(ApiParam<EmrSignRejectSDO> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN> result = new ApiResultObject<EMR_SIGN>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "Reject", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGN resultData = managerContainer.Run<EMR_SIGN>();
                    result = PackResult<EMR_SIGN>(resultData);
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
                    EMR_SIGN data = new EMR_SIGN();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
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
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "Delete", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
        [ActionName("UpdateList")]
        public ApiResult UpdateList(ApiParam<List<EMR_SIGN>> param)
        {
            try
            {
                ApiResultObject<List<EMR_SIGN>> result = new ApiResultObject<List<EMR_SIGN>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_SIGN> resultData = managerContainer.Run<List<EMR_SIGN>>();
                    result = PackResult<List<EMR_SIGN>>(resultData);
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
        public ApiResult CreateList(ApiParam<List<EMR_SIGN>> param)
        {
            try
            {
                ApiResultObject<List<EMR_SIGN>> result = new ApiResultObject<List<EMR_SIGN>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_SIGN> resultData = managerContainer.Run<List<EMR_SIGN>>();
                    result = PackResult<List<EMR_SIGN>>(resultData);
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
        [ActionName("Finish")]
        public ApiResult Finish(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<EMR_SIGN> result = new ApiResultObject<EMR_SIGN>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "Finish", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_SIGN resultData = managerContainer.Run<EMR_SIGN>();
                    result = PackResult<EMR_SIGN>(resultData);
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
        [ActionName("SignPdfSimCa")]
        public ApiResult SignPdfSimCa(ApiParam<EmrSignSimCaSDO> param)
        {
            try
            {
                ApiResultObject<EmrSignResultSDO> result = new ApiResultObject<EmrSignResultSDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "SignPdf", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EmrSignResultSDO resultData = managerContainer.Run<EmrSignResultSDO>();
                    result = PackResult<EmrSignResultSDO>(resultData);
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
        [ActionName("PatientAddAndSign")]
        public ApiResult PatientAddAndSign(ApiParam<EmrSignHsmSDO> param)
        {
            try
            {
                ApiResultObject<EmrSignResultSDO> result = new ApiResultObject<EmrSignResultSDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "PatientSign", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EmrSignResultSDO resultData = managerContainer.Run<EmrSignResultSDO>();
                    result = PackResult<EmrSignResultSDO>(resultData);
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
        [ActionName("PatientAddAndSignPdf")]
        public ApiResult PatientAddAndSignPdf(ApiParam<EmrSignPatientPdfSDO> param)
        {
            try
            {
                ApiResultObject<EmrSignResultSDO> result = new ApiResultObject<EmrSignResultSDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "PatientSign", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EmrSignResultSDO resultData = managerContainer.Run<EmrSignResultSDO>();
                    result = PackResult<EmrSignResultSDO>(resultData);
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
        [ActionName("Cancel")]
        public ApiResult Cancel(ApiParam<SignCancelSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "Cancel", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
        [ActionName("SignXmlBhyt")]
        public ApiResult SignXmlBhyt(ApiParam<SignXmlBhytSDO> param)
        {
            try
            {
                ApiResultObject<string> result = new ApiResultObject<string>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "SignPdf", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    string resultData = managerContainer.Run<string>();
                    result = PackResult<string>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Ký HSM file XML hồ sơ điều chỉnh mẫu 09/BH, sinh ra đúng profile chữ ký mà cổng giám định
        /// BHXH đã tiếp nhận (giống bản ký USB Token của FE). Trả về base64 của file XML đã ký.
        /// Tách riêng khỏi SignXmlBhyt vì luồng đó dùng profile SignXml130 khác hẳn.
        /// </summary>
        [HttpPost]
        [ActionName("SignXml09Bh")]
        public ApiResult SignXml09Bh(ApiParam<SignXml09BhSDO> param)
        {
            try
            {
                ApiResultObject<string> result = new ApiResultObject<string>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "SignPdf", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    string resultData = managerContainer.Run<string>();
                    result = PackResult<string>(resultData);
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
        [ActionName("GetSignPositionByDocuments")]
        public ApiResult GetSignPositionByDocuments(ApiParam<SignPositionByDocumentSDO> param)
        {
            ApiResultObject<List<SignPositionResultSDO>> result = new ApiResultObject<List<SignPositionResultSDO>>(null, false);
            try
            {
                if (param != null && param.ApiData != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrSignManager), "GetSignPositionByDocuments", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<SignPositionResultSDO> resultData = managerContainer.Run<List<SignPositionResultSDO>>();
                    result = PackResult<List<SignPositionResultSDO>>(resultData);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
