using System;
using System.Net.Http;
using System.Text;
using System.Web.Script.Serialization;

namespace EMR.StorageMigrator
{
    /// <summary>
    /// Goi API backend theo chuan ApiParam: POST {"ApiData": ..., "CommonParam": {}}.
    /// Tam thoi khong gui token (cac API dich danh dau AllowAnonymous).
    /// </summary>
    public class ApiClient : IDisposable
    {
        private readonly HttpClient _http;
        private readonly JavaScriptSerializer _json;

        public ApiClient(int timeoutSeconds)
        {
            _http = new HttpClient();
            _http.Timeout = TimeSpan.FromSeconds(timeoutSeconds > 0 ? timeoutSeconds : 600);
            _json = new JavaScriptSerializer();
            _json.MaxJsonLength = Int32.MaxValue;
        }

        public ApiResponse<T> Post<T>(string baseUri, string path, object apiData)
        {
            string url = Combine(baseUri, path);
            string body = _json.Serialize(new { ApiData = apiData, CommonParam = new { } });

            using (StringContent content = new StringContent(body, Encoding.UTF8, "application/json"))
            using (HttpResponseMessage response = _http.PostAsync(url, content).Result)
            {
                string raw = response.Content.ReadAsStringAsync().Result;
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(String.Format("HTTP {0} khi goi {1}: {2}", (int)response.StatusCode, url, Shorten(raw)));
                }

                if (String.IsNullOrWhiteSpace(raw) || raw.Trim() == "null")
                {
                    throw new Exception("API " + url + " tra ve rong (xem log backend).");
                }

                try
                {
                    return _json.Deserialize<ApiResponse<T>>(raw);
                }
                catch (Exception ex)
                {
                    throw new Exception("Khong doc duoc ket qua tu " + url + ": " + Shorten(raw), ex);
                }
            }
        }

        private static string Combine(string baseUri, string path)
        {
            return (baseUri ?? "").TrimEnd('/') + "/" + (path ?? "").TrimStart('/');
        }

        private static string Shorten(string text)
        {
            if (text == null) return "";
            return text.Length > 1000 ? text.Substring(0, 1000) + "..." : text;
        }

        public void Dispose()
        {
            _http.Dispose();
        }
    }
}
