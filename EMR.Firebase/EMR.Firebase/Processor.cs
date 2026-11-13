using Google.Apis.Auth.OAuth2;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;

namespace EMR.Firebase
{
    public class Processor
    {
        private const string CONFIG__ACCESSTOKEN = "EMR.Firebase.AccessToken.Uri";
        private const string CONFIG__FIREBASE_URL = "EMR.Firebase.FCM.Uri";

        private static string accesstoken;
        public static string ACCESSTOKEN
        {
            get
            {
                if (accesstoken == null)
                {
                    accesstoken = System.Configuration.ConfigurationManager.AppSettings[CONFIG__ACCESSTOKEN] ?? "";
                }
                return accesstoken;
            }
        }

        private static string firebaseUrl;
        public static string FIREBASE_URL
        {
            get
            {
                if (firebaseUrl == null)
                {
                    firebaseUrl = System.Configuration.ConfigurationManager.AppSettings[CONFIG__FIREBASE_URL] ?? "";
                }
                return firebaseUrl;
            }
        }

        private static async Task<string> GetAccessTokenAsync()
        {
            // Đường dẫn đến file Service Account JSON
            var serviceAccountPath = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), "service-account.json");

            // Đọc file JSON
            GoogleCredential credential;
            using (var stream = new FileStream(serviceAccountPath, FileMode.Open, FileAccess.Read))
            {
                credential = GoogleCredential.FromStream(stream)
                    .CreateScoped(ACCESSTOKEN);
            }

            // Lấy Access Token
            var accessToken = await credential.UnderlyingCredential.GetAccessTokenForRequestAsync();
            return accessToken;
        }

        private static readonly HttpClient httpClient = new HttpClient();

        public static async Task SendMessageAsync(string jsonMessage)
        {
            // Lấy Access Token từ Firebase
            var accessToken = await GetAccessTokenAsync();

            // Tạo yêu cầu HTTP
            var request = new HttpRequestMessage(HttpMethod.Post, FIREBASE_URL);
            request.Headers.Add("Authorization", "Bearer " + accessToken);
            request.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");

            // Gửi yêu cầu HTTP
            var response = await httpClient.SendAsync(request);

            // Kiểm tra kết quả
            if (response.IsSuccessStatusCode)
            {
                LogSystem.Info("Notification sent successfully!");
            }
            else
            {
                LogSystem.Info("Failed to send notification. Status code: " + response.StatusCode);
                var responseContent = await response.Content.ReadAsStringAsync();
                LogSystem.Info("responseContent: " + responseContent);
            }
        }
    }
}
