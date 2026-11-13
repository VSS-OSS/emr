using Inventec.Token.ResourceSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Mvc;

namespace EMR.API
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            //Cai dat thu vien bang nuget
            //Install-Package Microsoft.AspNet.WebApi -Version 5.2.3
            //Install-Package Microsoft.AspNet.WebApi.Cors -Version 5.2.3
            config.EnableCors();
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}", //Copy ca dong nay de su dung duoc nhieu Get, GetView...
                defaults: new { id = RouteParameter.Optional }
            );
            config.Filters.Add(new ApiAuthenticationFilter()); //Comment neu ko co nhu cau xac thuc request
            AreaRegistration.RegisterAllAreas();
        }
    }
}
