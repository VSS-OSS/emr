using EMR.API.Base;
using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public partial class EmrDocumentPairRuleController : BaseApiController
    {
        [HttpPost]
        [ActionName("TestRule")]
        public ApiResult TestRule(ApiParam<PairRuleTestSDO> param)
        {
            try
            {
                ApiResultObject<PairRuleTestResultSDO> result = new ApiResultObject<PairRuleTestResultSDO>(null);
                if (param != null && param.ApiData != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;

                    var sdo = param.ApiData;
                    var resultData = new PairRuleTestResultSDO();

                    PairRuleResolver.InvalidateCache(sdo.GroupCode);
                    string pairKey;
                    long? examCategoryId;
                    PairRuleResolver.Resolve(sdo.HisCode, sdo.GroupCode, out pairKey, out examCategoryId);

                    resultData.PairKey = pairKey;
                    resultData.ExamCategoryId = examCategoryId;

                    if (examCategoryId.HasValue)
                    {
                        var category = new EMR.GetManager.GetEmrExamCategoryBO.GetEmrExamCategoryBusiness().Get<EMR_EXAM_CATEGORY>(examCategoryId.Value);
                        if (category != null)
                        {
                            resultData.ExamCategoryName = category.CATEGORY_NAME;
                        }
                    }

                    result = PackResult<PairRuleTestResultSDO>(resultData);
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
        [ActionName("Backfill")]
        public ApiResult Backfill(ApiParam<BackfillRequestSDO> param)
        {
            try
            {
                ApiResultObject<BackfillResultSDO> result = new ApiResultObject<BackfillResultSDO>(null);
                if (param != null && param.ApiData != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;

                    var request = param.ApiData;
                    int batchSize = request.BatchSize > 0 ? request.BatchSize : 500;

                    long totalProcessed, totalUpdated, totalSkipped, totalError;
                    PairRuleResolver.Backfill(request.GroupCode, batchSize, out totalProcessed, out totalUpdated, out totalSkipped, out totalError);

                    var resultData = new BackfillResultSDO();
                    resultData.TotalProcessed = totalProcessed;
                    resultData.TotalUpdated = totalUpdated;
                    resultData.TotalSkipped = totalSkipped;
                    resultData.TotalError = totalError;

                    result = PackResult<BackfillResultSDO>(resultData);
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
