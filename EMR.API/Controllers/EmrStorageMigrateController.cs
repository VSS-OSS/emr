using EMR.API.Base;
using EMR.BusinessManager.Manager;
using EMR.SDO;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace EMR.API.Controllers
{
    /// <summary>
    /// Chuyen file EMR tu o dia FSS sang MongoDB (GridFS), dung cho tool EmrStorageMigrator.
    ///   POST api/EmrStorageMigrate/Check     chay thu, khong ghi gi
    ///   POST api/EmrStorageMigrate/Migrate   chep sang GridFS, doi soat qua FSS, doi URL trong CSDL EMR
    ///   POST api/EmrStorageMigrate/Rollback  doi URL ve duong dan cu
    /// Tam thoi khong yeu cau token. API chi hoat dong khi EMR.StorageMigrate.Enabled = true trong Web.config.
    /// </summary>
    public partial class EmrStorageMigrateController : BaseApiController
    {
        [HttpPost]
        [AllowAnonymous]
        [ActionName("Check")]
        public ApiResult Check(ApiParam<EmrStorageMigrateSDO> param)
        {
            return this.Run(param, "Check");
        }

        [HttpPost]
        [AllowAnonymous]
        [ActionName("Migrate")]
        public ApiResult Migrate(ApiParam<EmrStorageMigrateSDO> param)
        {
            return this.Run(param, "Migrate");
        }

        [HttpPost]
        [AllowAnonymous]
        [ActionName("Rollback")]
        public ApiResult Rollback(ApiParam<EmrStorageMigrateSDO> param)
        {
            return this.Run(param, "Rollback");
        }

        private ApiResult Run(ApiParam<EmrStorageMigrateSDO> param, string action)
        {
            try
            {
                ApiResultObject<List<EmrStorageMigrateResultSDO>> result = new ApiResultObject<List<EmrStorageMigrateResultSDO>>(null, false);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    this.commonParam = param.CommonParam;
                    ManagerContainer managerContainer = new ManagerContainer(typeof(EmrStorageMigrateManager), action, new object[] { param.CommonParam }, new object[] { param.ApiData });
                    List<EmrStorageMigrateResultSDO> resultData = managerContainer.Run<List<EmrStorageMigrateResultSDO>>();
                    result = PackResult<List<EmrStorageMigrateResultSDO>>(resultData);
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
