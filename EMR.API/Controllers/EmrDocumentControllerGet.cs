using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.GetManager.GetDocumentBO.EmrDocument.Ev;
using EMR.GetManager.GetDocumentBO.EmrDocument.V;
using EMR.GetManager.Manager;
using EMR.SDO;
using EMR.TDO;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrDocumentController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrDocumentFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<EmrDocumentFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<EMR_DOCUMENT>> result = new ApiResultObject<List<EMR_DOCUMENT>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentGetManager), "Get", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EMR_DOCUMENT> resultData = managerContainer.Run<List<EMR_DOCUMENT>>();
                    result = PackResult<List<EMR_DOCUMENT>>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrDocumentViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<EmrDocumentViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_EMR_DOCUMENT>> result = new ApiResultObject<List<V_EMR_DOCUMENT>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentGetManager), "GetView", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<V_EMR_DOCUMENT> resultData = managerContainer.Run<List<V_EMR_DOCUMENT>>();
                    result = PackResult<List<V_EMR_DOCUMENT>>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrDocumentMergeViewFilterQuery>), "param")]
        [ActionName("GetViewMerge")]
        public ApiResult GetViewMerge(ApiParam<EmrDocumentMergeViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_EMR_DOCUMENT>> result = new ApiResultObject<List<V_EMR_DOCUMENT>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentGetManager), "GetView", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<V_EMR_DOCUMENT> resultData = managerContainer.Run<List<V_EMR_DOCUMENT>>();
                    result = PackResult<List<V_EMR_DOCUMENT>>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrDocumentCountFilter>), "param")]
        [ActionName("GetCount")]
        public ApiResult GetCount(ApiParam<EmrDocumentCountFilter> param)
        {
            try
            {
                ApiResultObject<EmrDocumentCountSDO> result = new ApiResultObject<EmrDocumentCountSDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentGetManager), "GetSdo", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EmrDocumentCountSDO resultData = managerContainer.Run<EmrDocumentCountSDO>();
                    result = PackResult<EmrDocumentCountSDO>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrDocumentCountByHisCodeFilter>), "param")]
        [ActionName("CountByHisCode")]
        public ApiResult CountByHisCode(ApiParam<EmrDocumentCountByHisCodeFilter> param)
        {
            try
            {
                ApiResultObject<long?> result = new ApiResultObject<long?>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentGetManager), "CountByHisCode", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    CountByHisCodeSDO resultData = managerContainer.Run<CountByHisCodeSDO>();
                    result = resultData != null ? PackResult<long?>(resultData.Count) : PackResult<long?>(null);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<EmrDocumentWatermarkFilter>), "param")]
        [ActionName("GetWatermark")]
        public ApiResult GetWatermark(ApiParam<EmrDocumentWatermarkFilter> param)
        {
            try
            {
                ApiResultObject<EmrDocumentWatermarkSDO> result = new ApiResultObject<EmrDocumentWatermarkSDO>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentGetManager), "GetSdo", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    EmrDocumentWatermarkSDO resultData = managerContainer.Run<EmrDocumentWatermarkSDO>();
                    result = PackResult<EmrDocumentWatermarkSDO>(resultData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        [ApiParamFilter(typeof(ApiParam<EmrDocumentPatientFilter>), "param")]
        [ActionName("GetForPatient")]
        public ApiResult GetForPatient(ApiParam<EmrDocumentPatientFilter> param)
        {
            try
            {
                ApiResultObject<List<DocumentPatientTDO>> result = new ApiResultObject<List<DocumentPatientTDO>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrDocumentGetManager), "GetTdo", new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<DocumentPatientTDO> resultData = managerContainer.Run<List<DocumentPatientTDO>>();
                    result = PackResult<List<DocumentPatientTDO>>(resultData);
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
