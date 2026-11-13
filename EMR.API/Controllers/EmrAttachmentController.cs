using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Net;
using System.Net.Http;
using System.Collections.Generic;
using System.Web.Http;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace EMR.API.Controllers
{
    public partial class EmrAttachmentController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<EmrAttachmentSDO> param)
        {
            try
            {
                ApiResultObject<EMR_ATTACHMENT> result = new ApiResultObject<EMR_ATTACHMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrAttachmentManager), "Create", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_ATTACHMENT resultData = managerContainer.Run<EMR_ATTACHMENT>();
                    result = PackResult<EMR_ATTACHMENT>(resultData);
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
        public ApiResult Update(ApiParam<EMR_ATTACHMENT> param)
        {
            try
            {
                ApiResultObject<EMR_ATTACHMENT> result = new ApiResultObject<EMR_ATTACHMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrAttachmentManager), "Update", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_ATTACHMENT resultData = managerContainer.Run<EMR_ATTACHMENT>();
                    result = PackResult<EMR_ATTACHMENT>(resultData);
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
        public ApiResult Lock(ApiParam<EMR_ATTACHMENT> param)
        {
            try
            {
                ApiResultObject<EMR_ATTACHMENT> result = new ApiResultObject<EMR_ATTACHMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrAttachmentManager), "Lock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_ATTACHMENT resultData = managerContainer.Run<EMR_ATTACHMENT>();
                    result = PackResult<EMR_ATTACHMENT>(resultData);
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
        public ApiResult Unlock(ApiParam<EMR_ATTACHMENT> param)
        {
            try
            {
                ApiResultObject<EMR_ATTACHMENT> result = new ApiResultObject<EMR_ATTACHMENT>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrAttachmentManager), "Unlock", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EMR_ATTACHMENT resultData = managerContainer.Run<EMR_ATTACHMENT>();
                    result = PackResult<EMR_ATTACHMENT>(resultData);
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
                    EMR_ATTACHMENT data = new EMR_ATTACHMENT();
                    data.ID = param.ApiData;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrAttachmentManager), "Delete", new object[] { param.CommonParam }, new object[] { data });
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

                MultipartMemoryStreamProvider streamProvider = new MultipartMemoryStreamProvider();
                return await this.Request.Content.ReadAsMultipartAsync(streamProvider).ContinueWith<ApiResult>((ts) =>
                {
                    MultipartMemoryStreamProvider stream = ts.Result;
                    ApiResultObject<EMR_ATTACHMENT> result = new ApiResultObject<EMR_ATTACHMENT>(null, false);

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
                    ApiParam<EmrAttachmentSDO> param = JsonConvert.DeserializeObject<ApiParam<EmrAttachmentSDO>>(data);
                    param.ApiData.Base64Data = base64Data;
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrAttachmentManager), "Create", new object[] { commonParam }, new object[] { param.ApiData });
                    EMR_ATTACHMENT resultData = managerContainer.Run<EMR_ATTACHMENT>();
                    result = PackResult<EMR_ATTACHMENT>(resultData);

                    return new ApiResult(result, this.ActionContext);
                });
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

    }
}
