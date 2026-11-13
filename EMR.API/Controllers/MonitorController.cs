using EMR.API.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EMR.API.Controllers
{
    /// <summary>
    /// Endpoint giam sat song/chet cua service (dung cho cong cu giam sat, khong phai API nghiep vu).
    /// GET api/Monitor/Ping        : IIS/app pool con song hay khong (KHONG cham DB).
    /// GET api/Monitor/HealthCheck : con noi duoc CSDL hay khong (200 / 503).
    /// Luu y: khong dat 'using System.Web.Mvc' trong file nay - [AllowAnonymous] se bind sang
    /// attribute cua MVC, ApiAuthenticationFilter khong nhan ra va endpoint tra 401.
    /// </summary>
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public class MonitorController : BaseApiController
    {
        /// <summary>
        /// Readiness: 200 khi truy van duoc CSDL, 503 khi khong, 500 khi loi cau hinh.
        /// Probe di thang bang "SELECT 1 FROM DUAL" tren DbContext, KHONG qua Manager/DAO:
        /// ban truoc goi EmrConfigGetManager roi kiem (!param.HasException && data != null) nen
        /// LUON tra 200: tang DAO (EmrConfigGet.Get) bat exception Oracle, tra ve List RONG NON-NULL
        /// va khong bat HasException, nen dieu kien do khong bao gio sai va nhanh 503 la code chet.
        /// </summary>
        [HttpGet]
        [ActionName("HealthCheck")]
        [AllowAnonymous]
        public ApiResult HealthCheck()
        {
            try
            {
                //Tien-kiem cau hinh: thieu/doi ten connectionString thi EF5 nem InvalidOperationException
                //("No connection string named ... could be found"), KHONG phai ConfigurationErrorsException,
                //nen khong tien-kiem o day thi loi cau hinh deploy se bi bao cao thanh "Oracle chet" (503).
                if (System.Configuration.ConfigurationManager.ConnectionStrings["Entities"] == null)
                {
                    LogSystem.Error("MonitorController.HealthCheck: thieu connectionString \"Entities\" trong Web.config");
                    throw new HttpResponseException(
                        Request.CreateResponse(HttpStatusCode.InternalServerError, "Configuration error"));
                }

                int probe;
                using (var ctx = new Entities())
                {
                    //Bat buoc boc using: probe chay dinh ky, khong dispose se ro ri connection pool.
                    //EntityFramework 5: Database.SqlQuery<T> tra ve IEnumerable<T> nen can using System.Linq.

                    //Chan thoi gian chay cau lenh. EF5 KHONG co Database.CommandTimeout (do la EF6) nen phai
                    //di qua ObjectContext; OracleCommand.CommandTimeout mac dinh = 0 = cho VO HAN.
                    //"Connection Timeout" trong connectionString chi chan buoc Open, khong chan buoc query:
                    //khi Oracle mo duoc session nhung cau lenh khong tra ve (DB treo o tang duoi) thi
                    //request se treo mai, poller 30s/lan se don thread IIS + connection pool va
                    //chinh endpoint giam sat tro thanh nguyen nhan lam service chet.
                    ((System.Data.Entity.Infrastructure.IObjectContextAdapter)ctx).ObjectContext.CommandTimeout = 10;

                    probe = ctx.Database.SqlQuery<int>("SELECT 1 FROM DUAL").FirstOrDefault();
                }

                if (probe == 1)
                {
                    return new ApiResult(new ApiResultObject<bool>(true, true), this.ActionContext);
                }

                LogSystem.Error("MonitorController.HealthCheck: probe SELECT 1 FROM DUAL tra ve " + probe);
                throw new HttpResponseException(
                    Request.CreateResponse(HttpStatusCode.ServiceUnavailable, "Database not reachable"));
            }
            catch (HttpResponseException)
            {
                //Bat buoc: thieu nhanh nay thi 503 o tren bi catch(Exception) ben duoi bat lai va doi ma trang thai.
                throw;
            }
            catch (System.Configuration.ConfigurationErrorsException ex)
            {
                //Chi con bat loi PARSE section config (vd <oracle.manageddataaccess.client> sai cu phap).
                //Truong hop thieu connectionString da duoc tien-kiem o dau ham (EF5 nem InvalidOperationException).
                //Cac loi cau hinh khac (thieu ODP.NET -> ArgumentException, sai metadata res:// -> MetadataException)
                //van roi xuong 503; phan biet bang loai exception ghi trong Logs\LogSystem.txt.
                LogSystem.Error(ex);
                throw new HttpResponseException(
                    Request.CreateResponse(HttpStatusCode.InternalServerError, "Configuration error"));
            }
            catch (Exception ex)
            {
                //Moi loi phat sinh tu probe (ORA-*, timeout, TNS...) deu la "khong phuc vu duoc" = 503.
                //Chi tiet loi chi ghi log, KHONG tra ra client (endpoint nay khong yeu cau xac thuc).
                LogSystem.Error(ex);
                throw new HttpResponseException(
                    Request.CreateResponse(HttpStatusCode.ServiceUnavailable, "Database not reachable"));
            }
        }

        /// <summary>
        /// Liveness: KHONG cham DB, khong khoi tao Manager/EF. Luon 200 khi app pool con song.
        /// </summary>
        [HttpGet]
        [ActionName("Ping")]
        [AllowAnonymous]
        public ApiResult Ping()
        {
            //Gan chuoi rong thay vi null de body cua cac service giong nhau
            //(MOS serialize voi NullValueHandling.Ignore nen field null bi luoc bo).
            PingSDO data = new PingSDO { Service = "", ServerTime = "", MachineName = "", BuildTime = "" };
            bool success = false;
            try
            {
                //Khong dung Inventec.Common.DateTime (khong project .API nao reference) lan
                //Inventec.Common.TypeConvert (chi ACS.API/MOS.API co) - de 1 file nay dung chung
                //nguyen van cho ca 4 service.
                DateTime now = DateTime.Now;

                data.Service = System.Configuration.ConfigurationManager
                                   .AppSettings["Inventec.Token.ResourceSystem.ResourceSystemCode"] ?? "";
                data.ServerTime = now.ToString("yyyy-MM-dd HH:mm:ss");
                data.ServerTimeNumber = long.Parse(now.ToString("yyyyMMddHHmmss"));
                data.MachineName = Environment.MachineName;

                try
                {
                    //Dung CodeBase (duong dan bin goc), KHONG dung Location: duoi IIS thi Location
                    //tro vao Temporary ASP.NET Files (shadow copy) nen khong phai thoi diem deploy.
                    string dllPath = new Uri(System.Reflection.Assembly.GetExecutingAssembly().CodeBase).LocalPath;
                    data.BuildTime = System.IO.File.GetLastWriteTime(dllPath).ToString("yyyy-MM-dd HH:mm:ss");
                    data.UptimeSeconds = (long)(now - System.Diagnostics.Process
                                                        .GetCurrentProcess().StartTime).TotalSeconds;
                }
                catch (Exception exInfo)
                {
                    LogSystem.Warn(exInfo);
                }

                success = true;
            }
            catch (Exception ex)
            {
                //Tuyet doi khong 'return null': Web API se nem InvalidOperationException (500 tho).
                LogSystem.Warn(ex);
            }

            return new ApiResult(new ApiResultObject<PingSDO>(data, success), this.ActionContext);
        }

        public class PingSDO
        {
            public string Service { get; set; }
            public string ServerTime { get; set; }
            public long ServerTimeNumber { get; set; }
            public string MachineName { get; set; }
            public string BuildTime { get; set; }
            public long UptimeSeconds { get; set; }
        }
    }
}
