using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using EMR.TDO;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrDocumentController : BaseApiController
    {
        [HttpPost]
        [ActionName("CreateByTdo")]
        public ApiResult CreateByTdo(ApiParam<DocumentTDO> param)
        {
            try
            {
                ApiResultObject<DocumentTDO> result = new ApiResultObject<DocumentTDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    DocumentTDO resultData = managerContainer.Run<DocumentTDO>();
                    result = PackResult<DocumentTDO>(resultData);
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
        [ActionName("CreateAndSignHsm")]
        public ApiResult CreateAndSignHsm(ApiParam<HsmSignCreateTDO> param)
        {
            try
            {
                ApiResultObject<HsmSignCreateTDO> result = new ApiResultObject<HsmSignCreateTDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "CreateAndSign", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    HsmSignCreateTDO resultData = managerContainer.Run<HsmSignCreateTDO>();
                    result = PackResult<HsmSignCreateTDO>(resultData);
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
        [ActionName("CreateAndSignUsb")]
        public ApiResult CreateAndSignUsb(ApiParam<UsbSignCreateTDO> param)
        {
            try
            {
                ApiResultObject<UsbSignCreateTDO> result = new ApiResultObject<UsbSignCreateTDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "CreateAndSign", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    UsbSignCreateTDO resultData = managerContainer.Run<UsbSignCreateTDO>();
                    result = PackResult<UsbSignCreateTDO>(resultData);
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
        [ActionName("UpdateByTdo")]
        public ApiResult UpdateByTdo(ApiParam<DocumentTDO> param)
        {
            try
            {
                ApiResultObject<DocumentTDO> result = new ApiResultObject<DocumentTDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "UpdateTdo", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    DocumentTDO resultData = managerContainer.Run<DocumentTDO>();
                    result = PackResult<DocumentTDO>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_DOCUMENT> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT> result = new ApiResultObject<EMR_DOCUMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT resultData = managerContainer.Run<EMR_DOCUMENT>();
                    result = PackResult<EMR_DOCUMENT>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_DOCUMENT> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT> result = new ApiResultObject<EMR_DOCUMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT resultData = managerContainer.Run<EMR_DOCUMENT>();
                    result = PackResult<EMR_DOCUMENT>(resultData);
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
                    EMR_DOCUMENT data = new EMR_DOCUMENT();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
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
        [ActionName("CreateWithFile")]
        public async Task<ApiResult> CreateWithFile()
        {
            try
            {
                if (!Request.Content.IsMimeMultipartContent())
                {
                    throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotAcceptable, "This request is not properly formatted"));
                }

                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();

                MultipartMemoryStreamProvider streamProvider = new MultipartMemoryStreamProvider();
                return await this.Request.Content.ReadAsMultipartAsync(streamProvider).ContinueWith<ApiResult>((ts) =>
                {
                    MultipartMemoryStreamProvider stream = ts.Result;
                    ApiResultObject<DocumentTDO> result = new ApiResultObject<DocumentTDO>(null, false);

                    string data = null;
                    string base64Data = null;
                    foreach (var st in stream.Contents)
                    {
                        if ("File".Equals(st.Headers.ContentDisposition.Name))
                        {
                            byte[] fileBytes = st.ReadAsByteArrayAsync().Result;
                            base64Data = Convert.ToBase64String(fileBytes);
                        }
                        else if ("Data".Equals(st.Headers.ContentDisposition.Name))
                        {
                            data = Uri.UnescapeDataString(st.ReadAsStringAsync().Result);
                        }
                    }
                    ApiParam<DocumentTDO> param = JsonConvert.DeserializeObject<ApiParam<DocumentTDO>>(data);
                    if (param.ApiData.OriginalVersion == null) param.ApiData.OriginalVersion = new VersionTDO();
                    param.ApiData.OriginalVersion.Base64Data = base64Data;
                    param.ApiData.Loginname = loginname;
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "Create", new object[] { commonParam }, new object[] { param.ApiData });
                    DocumentTDO resultData = managerContainer.Run<DocumentTDO>();
                    if (resultData != null && resultData.OriginalVersion != null) resultData.OriginalVersion.Base64Data = null;
                    result = PackResult<DocumentTDO>(resultData);

                    return new ApiResult(result, this.ActionContext);
                });
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("MediRecordChecking")]
        [AllowAnonymous]
        public ApiResult MediRecordChecking(ApiParam<string> param)
        {
            try
            {
                ApiResultObject<MediRecordCheckingResultSDO> result = new ApiResultObject<MediRecordCheckingResultSDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "MediRecordChecking", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    MediRecordCheckingResultSDO resultData = managerContainer.Run<MediRecordCheckingResultSDO>();
                    result = PackResult<MediRecordCheckingResultSDO>(resultData);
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
        [ActionName("MakeDocumentMerge")]
        public ApiResult MakeDocumentMerge(ApiParam<string> param)
        {
            try
            {
                ApiResultObject<string> result = new ApiResultObject<string>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "MakeDocumentMerge", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
        [ActionName("MakeDocumentMergeBySdo")]
        public ApiResult MakeDocumentMergeBySdo(ApiParam<DocumentMergeSDO> param)
        {
            try
            {
                ApiResultObject<string> result = new ApiResultObject<string>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "MakeDocumentMerge", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
        [ActionName("Issued")]
        public ApiResult Issued(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT> result = new ApiResultObject<EMR_DOCUMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    EMR_DOCUMENT data = new EMR_DOCUMENT();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "Issued", new object[] { param.CommonParam }, new object[] { data });
                    EMR_DOCUMENT resultData = managerContainer.Run<EMR_DOCUMENT>();
                    result = PackResult<EMR_DOCUMENT>(resultData);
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
        [ActionName("Disissued")]
        public ApiResult Disissued(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT> result = new ApiResultObject<EMR_DOCUMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    EMR_DOCUMENT data = new EMR_DOCUMENT();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "Disissued", new object[] { param.CommonParam }, new object[] { data });
                    EMR_DOCUMENT resultData = managerContainer.Run<EMR_DOCUMENT>();
                    result = PackResult<EMR_DOCUMENT>(resultData);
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
        public ApiResult Cancel(ApiParam<EmrDocumentCancelSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "Cancel", new object[] { param.CommonParam }, new object[] { param.ApiData });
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
                    List<EMR_DOCUMENT> datas = new List<EMR_DOCUMENT>();
                    foreach (var item in param.ApiData)
                    {
                        datas.Add(new EMR_DOCUMENT { ID = item });
                    }

                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "Delete", new object[] { param.CommonParam }, new object[] { datas });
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
        [ActionName("VerifySignData")]
        [AllowAnonymous]
        public ApiResult VerifySignData(ApiParam<VerifySignDataTDO> param)
        {
            try
            {
                ApiResultObject<VerifySignDataTDO> result = new ApiResultObject<VerifySignDataTDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;

                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "VerifySignData", new object[] { param.CommonParam }, new object[] { param });
                    VerifySignDataTDO resultData = managerContainer.Run<VerifySignDataTDO>();
                    result = PackResult<VerifySignDataTDO>(resultData);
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
        [ActionName("DeleteByCode")]
        public ApiResult DeleteByCode(ApiParam<string> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    EMR_DOCUMENT data = new EMR_DOCUMENT();
                    data.DOCUMENT_CODE = param.ApiData;
                    Inventec.Common.Logging.LogSystem.Info("Input: DOCUMENT_CODE = " + data.DOCUMENT_CODE);
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "DeleteByCode", new object[] { param.CommonParam }, new object[] { data });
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
        [ActionName("DownloadFile")]
        public ApiResult DownloadFile(ApiParam<EmrDocumentDownloadFileSDO> param)
        {
            try
            {
                ApiResultObject<List<EmrDocumentFileSDO>> result = new ApiResultObject<List<EmrDocumentFileSDO>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "DownloadFile", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EmrDocumentFileSDO> resultData = managerContainer.Run<List<EmrDocumentFileSDO>>();
                    result = PackResult<List<EmrDocumentFileSDO>>(resultData);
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
        [ActionName("UpdateInfoSdo")]
        public ApiResult UpdateByTdo(ApiParam<EmrDocumentInfoSDO> param)
        {
            try
            {
                ApiResultObject<EMR_DOCUMENT> result = new ApiResultObject<EMR_DOCUMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "UpdateTdo", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_DOCUMENT resultData = managerContainer.Run<EMR_DOCUMENT>();
                    result = PackResult<EMR_DOCUMENT>(resultData);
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
        [ActionName("CreateHashData")]
        public ApiResult CreateHashData(ApiParam<DocumentSignatureGeneratorTDO> param)
        {
            try
            {
                ApiResultObject<DocumentSignatureGeneratorTDO> result = new ApiResultObject<DocumentSignatureGeneratorTDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    DocumentSignatureGeneratorTDO resultData = managerContainer.Run<DocumentSignatureGeneratorTDO>();
                    result = PackResult<DocumentSignatureGeneratorTDO>(resultData);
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
        [ActionName("EmbedderPdfSignature")]
        public ApiResult EmbedderPdfSignature(ApiParam<DocumentSignatureGeneratorTDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    DocumentSignatureGeneratorTDO resultData = managerContainer.Run<DocumentSignatureGeneratorTDO>();
                    result = PackResult<bool>(resultData != null);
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
