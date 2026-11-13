using EMR.ConfigManager;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EMR.HSMServer.VietRad
{
    class HsmVietradProcessor : BusinessBase, IHSMServer
    {
        private string alg = "SHA1withRSA";
        private string SignHashApi = "/api/pdf/sign/hashdata";
        private string EndCertApi = "/api/account/endcert";
        private HSMData hSMData;
        private string URI;
        private const string RFC822DateFormat = "ddd, dd MMM yyyy HH:mm:ss \\G\\M\\T";

        internal HsmVietradProcessor(CommonParam param, HSMData data)
            : base(param)
        {
            if (String.IsNullOrWhiteSpace(EmrSignCFG.HSM_VIETRAD))
            {
                throw new Exception("Chua cau hinh he thong HSM VIETRAD");
            }

            if (data == null)
            {
                throw new Exception("Sai thong tin cau nguoi ky");
            }

            this.URI = EmrSignCFG.HSM_VIETRAD;
            this.hSMData = data;

            if (String.IsNullOrWhiteSpace(URI) || String.IsNullOrWhiteSpace(hSMData.Id) || String.IsNullOrWhiteSpace(hSMData.Key))
            {
                throw new Exception("Cau hinh he thong HSM VIETRAD co du lieu rong");
            }
        }

        bool IHSMServer.CheckSignOffline(object[] data)
        {
            return false;
        }

        string IHSMServer.GetCertificate()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(URI);
                client.DefaultRequestHeaders.Accept.Clear();

                string sendJsonData = string.Empty;
                client.DefaultRequestHeaders.Add("Authorization", GetAuthorization("GET", this.EndCertApi, sendJsonData));

                HttpResponseMessage response = client.GetAsync(this.EndCertApi).Result;
                try
                {
                    if (response == null || !response.IsSuccessStatusCode)
                    {
                        int statusCode = response.StatusCode.GetHashCode();
                        throw new Exception(string.Format("Loi khi goi API: {0}. StatusCode: {1}", URI, statusCode));
                    }
                    else
                    {
                        string result = response.Content.ReadAsStringAsync().Result;
                        if (!String.IsNullOrWhiteSpace(result))
                        {
                            return result;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error("GetCertificate Error ", ex);
                }
            }

            return "";
        }

        string IHSMServer.SignHash(string hashData)
        {
            string rs = "";
            byte[] data = StringToByteArray(hashData);
            string dataSignByteSHa1 = Convert.ToBase64String(data);

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(URI);
                client.DefaultRequestHeaders.Accept.Clear();

                var signByte = new
                {
                    hashalg = this.alg,
                    base64hash = dataSignByteSHa1
                };

                string sendJsonData = JsonConvert.SerializeObject(signByte);
                Inventec.Common.Logging.LogSystem.Info("_____sendJsonData : " + sendJsonData);

                client.DefaultRequestHeaders.Add("Authorization", GetAuthorization("POST", this.SignHashApi, sendJsonData));

                HttpResponseMessage response = client.PostAsync(this.SignHashApi, new StringContent(sendJsonData, Encoding.UTF8, "application/json")).Result;
                try
                {
                    if (response == null || !response.IsSuccessStatusCode)
                    {
                        int statusCode = response.StatusCode.GetHashCode();
                        throw new Exception(string.Format("Loi khi goi API: {0}. StatusCode: {1}", URI, statusCode));
                    }
                    else
                    {
                        rs = response.Content.ReadAsStringAsync().Result;
                        ResultDataADO result = JsonConvert.DeserializeObject<ResultDataADO>(rs);
                        if (result.status == 0)
                        {
                            return result.obj.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("rs", rs), ex);
                }
            }

            return rs;
        }

        private byte[] StringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }

        private string GetAuthorization(string method, string api, string conent)
        {
            string result = "";
            try
            {
                string requestTimeStamp = GetUnixTimstamp();
                string nonce = Guid.NewGuid().ToString("N");
                var dateNow = getUnixTimstamp(Convert.ToInt64(requestTimeStamp));
                Inventec.Common.Logging.LogSystem.Debug("dateNow: " + dateNow);

                string scheme = "";
                string host = "";
                string port = "80";

                string[] splitData = this.URI.Split('/');
                for (int i = 0; i < splitData.Length; i++)
                {
                    if (!String.IsNullOrWhiteSpace(splitData[i]))
                    {
                        if (String.IsNullOrWhiteSpace(scheme))
                        {
                            scheme = splitData[i].Trim(':');
                        }
                        else if (String.IsNullOrWhiteSpace(host))
                        {
                            if (splitData[i].Contains(":"))
                            {
                                string[] splitHost = splitData[i].Split(':');
                                host = splitHost[0];
                                port = splitHost[1];
                            }
                            else
                            {
                                host = splitData[i];
                            }
                        }
                    }
                }

                var signatureRawData = new StringBuilder();
                signatureRawData.AppendFormat("{0}\n", method);
                signatureRawData.AppendFormat("{0}\n", scheme);
                signatureRawData.AppendFormat("{0}\n", host + ":" + port);
                signatureRawData.AppendFormat("{0}\n", api);

                if (method == "POST")
                {
                    signatureRawData.AppendFormat("{0}\n", "application/json; charset=utf-8");
                }

                signatureRawData.AppendFormat("{0}\n", hSMData.Id);
                signatureRawData.AppendFormat("{0}\n", nonce);
                signatureRawData.AppendFormat("{0}\n", dateNow);
                signatureRawData.AppendFormat("{0}\n", conent);

                byte[] signature_raw = Encoding.UTF8.GetBytes(signatureRawData.ToString());
                Inventec.Common.Logging.LogSystem.Debug("signatureRawData: " + signatureRawData.ToString());

                KeyedHashAlgorithm algorithm = new HMACSHA256();
                algorithm.Key = Convert.FromBase64String(hSMData.Key);

                byte[] signatureBytes = algorithm.ComputeHash(signature_raw);
                string digest = Convert.ToBase64String(signatureBytes);

                result = string.Format("{0} {1}:{2}:{3}:{4}", "HmacSHA256", hSMData.Id, nonce, digest, requestTimeStamp);

                Inventec.Common.Logging.LogSystem.Debug("GetAuthorization: " + result);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private string GetUnixTimstamp()
        {
            DateTime epochStart = new DateTime(1970, 01, 01, 0, 0, 0, 0, DateTimeKind.Utc);
            TimeSpan timeSpan = DateTime.UtcNow - epochStart;
            return Convert.ToUInt64(timeSpan.TotalSeconds).ToString();
        }

        protected string getUnixTimstamp(Int64 totalSeconds)
        {
            DateTime epochStart = new DateTime(1970, 01, 01, 0, 0, 0, 0, DateTimeKind.Utc);
            epochStart = epochStart.AddSeconds(totalSeconds);
            CultureInfo culture = new CultureInfo("En-us");
            return epochStart.ToString(RFC822DateFormat, culture);
        }

        string IHSMServer.SignXml(string hashData)
        {
            string rs = "";
            byte[] data = StringToByteArray(hashData);
            string dataSignByteSHa1 = Convert.ToBase64String(data);

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(URI);
                client.DefaultRequestHeaders.Accept.Clear();

                var signByte = new
                {
                    hashalg = this.alg,
                    base64hash = dataSignByteSHa1
                };

                string sendJsonData = JsonConvert.SerializeObject(signByte);
                Inventec.Common.Logging.LogSystem.Info("_____sendJsonData : " + sendJsonData);

                client.DefaultRequestHeaders.Add("Authorization", GetAuthorization("POST", this.SignHashApi, sendJsonData));

                HttpResponseMessage response = client.PostAsync(this.SignHashApi, new StringContent(sendJsonData, Encoding.UTF8, "application/json")).Result;
                try
                {
                    if (response == null || !response.IsSuccessStatusCode)
                    {
                        int statusCode = response.StatusCode.GetHashCode();
                        throw new Exception(string.Format("Loi khi goi API: {0}. StatusCode: {1}", URI, statusCode));
                    }
                    else
                    {
                        rs = response.Content.ReadAsStringAsync().Result;
                        ResultDataADO result = JsonConvert.DeserializeObject<ResultDataADO>(rs);
                        if (result.status == 0)
                        {
                            return result.obj.ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("rs", rs), ex);
                }
            }

            return rs;
        }
    }
}
