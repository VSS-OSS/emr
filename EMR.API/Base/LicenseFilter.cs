using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace EMR.API.Base
{
    public class LicenseFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(HttpActionContext filterContext)
        {

            base.OnActionExecuting(filterContext);
        }
    }
}