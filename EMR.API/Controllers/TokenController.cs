using EMR.API.Base;
using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Token.ResourceSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace EMR.API.Controllers
{
    public class TokenController : BaseApiController
    {
        [HttpPost]
        [ActionName("RemoveSession")]
        public ApiResult RemoveSession()
        {
            try
            {
                ApiResultObject<bool> result = PackResult(ResourceTokenManager.RemoveSession());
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