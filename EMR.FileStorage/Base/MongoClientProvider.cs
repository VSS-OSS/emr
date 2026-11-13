using System;
using System.Collections.Concurrent;
using System.Configuration;
using System.Linq;
using Inventec.Common.Logging;
using MongoDB.Driver;

namespace EMR.FileStorage.Base
{
    /// <summary>
    /// Khởi tạo và tái sử dụng MongoClient cho toàn bộ ứng dụng.
    /// - Áp dụng thông tin xác thực (authen) khai báo trong Web.config.
    /// - MongoClient đã có sẵn connection pool bên trong nên phải dùng lại,
    ///   không được new mới ở mỗi lan goi vì mỗi lần new là một lần bắt tay SCRAM lại từ đầu.
    /// </summary>
    public static class MongoClientProvider
    {
        /// <summary>Tên connection string khai báo trong section connectionStrings.</summary>
        public const string CONNECTION_STRING_NAME = "Mongodb";

        private static readonly ConcurrentDictionary<string, IMongoClient> CLIENT_CACHE =
            new ConcurrentDictionary<string, IMongoClient>();

        #region Cấu hình đọc từ Web.config

        private static string UserName { get { return GetString("emr.MongoDB.UserName", ""); } }
        private static string Password { get { return GetString("emr.MongoDB.Password", ""); } }
        private static string AuthDatabase { get { return GetString("emr.MongoDB.AuthDatabase", ""); } }
        private static string AuthMechanism { get { return GetString("emr.MongoDB.AuthMechanism", ""); } }
        private static string ReplicaSetName { get { return GetString("emr.MongoDB.ReplicaSetName", ""); } }
        private static string RetryWrites { get { return GetString("emr.MongoDB.RetryWrites", ""); } }
        private static string WriteConcernValue { get { return GetString("emr.MongoDB.WriteConcern", ""); } }
        private static bool UseSsl { get { return GetBool("emr.MongoDB.UseSsl", false); } }
        private static bool VerifySslCertificate { get { return GetBool("emr.MongoDB.VerifySslCertificate", true); } }
        private static int ConnectTimeoutSecond { get { return GetInt("emr.MongoDB.ConnectTimeoutSecond", 30); } }
        private static int ServerSelectionTimeoutSecond { get { return GetInt("emr.MongoDB.ServerSelectionTimeoutSecond", 30); } }
        private static int SocketTimeoutSecond { get { return GetInt("emr.MongoDB.SocketTimeoutSecond", 0); } }
        private static int MaxConnectionPoolSize { get { return GetInt("emr.MongoDB.MaxConnectionPoolSize", 100); } }

        /// <summary>Có bật xác thực MongoDB hay không, dựa vào việc đã khai báo UserName.</summary>
        public static bool AuthenEnabled { get { return !String.IsNullOrWhiteSpace(UserName); } }

        private static string GetString(string key, string defaultValue)
        {
            string value = ConfigurationManager.AppSettings[key];
            return String.IsNullOrWhiteSpace(value) ? defaultValue : value.Trim();
        }

        private static bool GetBool(string key, bool defaultValue)
        {
            bool value;
            return Boolean.TryParse(GetString(key, ""), out value) ? value : defaultValue;
        }

        private static int GetInt(string key, int defaultValue)
        {
            int value;
            return Int32.TryParse(GetString(key, ""), out value) ? value : defaultValue;
        }

        #endregion

        /// <summary>
        /// Lấy MongoClient dùng chung, đọc chuỗi kết nối từ section connectionStrings.
        /// </summary>
        public static IMongoClient GetClient()
        {
            ConnectionStringSettings entry = ConfigurationManager.ConnectionStrings[CONNECTION_STRING_NAME];
            if (entry == null || String.IsNullOrWhiteSpace(entry.ConnectionString))
            {
                throw new ConfigurationErrorsException(String.Format(
                    "Chua khai bao connection string ten '{0}' trong section connectionStrings cua Web.config.",
                    CONNECTION_STRING_NAME));
            }

            return GetClient(entry.ConnectionString);
        }

        /// <summary>
        /// Lấy MongoClient tương ứng với chuỗi kết nối. Client được cache theo
        /// chuỗi kết nối cùng thông tin xác thực đang cấu hình.
        /// </summary>
        public static IMongoClient GetClient(string connectionString)
        {
            if (String.IsNullOrWhiteSpace(connectionString))
            {
                throw new ConfigurationErrorsException(
                    "Chuoi ket noi MongoDB rong.");
            }

            string cacheKey = String.Format("{0}|{1}|{2}|{3}",
                connectionString.Trim(), UserName, AuthDatabase, AuthMechanism);

            return CLIENT_CACHE.GetOrAdd(cacheKey, key =>
            {
                MongoClientSettings settings = BuildSettings(connectionString);
                LogSystem.Info("Khoi tao MongoClient. " + DescribeSettings(settings));
                return new MongoClient(settings);
            });
        }

        /// <summary>
        /// Dựng MongoClientSettings từ chuỗi kết nối rồi áp cấu hình authen,
        /// replica set, SSL và timeout khai báo trong Web.config.
        /// </summary>
        public static MongoClientSettings BuildSettings(string connectionString)
        {
            MongoClientSettings settings;
            try
            {
                settings = MongoClientSettings.FromConnectionString(connectionString);
            }
            catch (ArgumentException ex)
            {
                // Driver tu choi chuoi ket noi co tham so authSource nhung khong kem user/password.
                // Truong hop nay xay ra khi tach thong tin dang nhap ra Web.config
                // nhung van de sot authSource lai trong chuoi ket noi.
                throw new ConfigurationErrorsException(
                    "Chuoi ket noi MongoDB khong hop le. Neu khai bao user/mat khau o cac key " +
                    "emr.MongoDB.UserName va emr.MongoDB.Password thi phai bo tham so authSource " +
                    "khoi chuoi ket noi va khai bao lai o key emr.MongoDB.AuthDatabase. " +
                    "Chi tiet loi tu driver: " + ex.Message, ex);
            }

            // Thông tin authen khai báo trong Web.config được ưu tiên hơn thông tin
            // nhúng sẵn trong chuỗi kết nối nếu có.
            MongoCredential credential = BuildCredential(settings);
            if (credential != null)
            {
                settings.Credential = credential;
            }

            if (!String.IsNullOrWhiteSpace(ReplicaSetName))
            {
                settings.ReplicaSetName = ReplicaSetName;
            }

            if (UseSsl)
            {
                settings.UseSsl = true;
                settings.VerifySslCertificate = VerifySslCertificate;
            }

            if (ConnectTimeoutSecond > 0)
            {
                settings.ConnectTimeout = TimeSpan.FromSeconds(ConnectTimeoutSecond);
            }

            if (ServerSelectionTimeoutSecond > 0)
            {
                settings.ServerSelectionTimeout = TimeSpan.FromSeconds(ServerSelectionTimeoutSecond);
            }

            if (SocketTimeoutSecond > 0)
            {
                settings.SocketTimeout = TimeSpan.FromSeconds(SocketTimeoutSecond);
            }

            if (MaxConnectionPoolSize > 0)
            {
                settings.MaxConnectionPoolSize = MaxConnectionPoolSize;
            }

            bool retryWrites;
            if (Boolean.TryParse(RetryWrites, out retryWrites))
            {
                settings.RetryWrites = retryWrites;
            }

            if (!String.IsNullOrWhiteSpace(WriteConcernValue))
            {
                settings.WriteConcern = ParseWriteConcern(WriteConcernValue);
            }

            settings.ApplicationName = "EMR.API";

            return settings;
        }

        /// <summary>
        /// Tạo MongoCredential theo cơ chế xác thực cấu hình trong Web.config.
        /// Trả về null khi không khai báo UserName, tức MongoDB không bật xác thực.
        /// </summary>
        private static MongoCredential BuildCredential(MongoClientSettings settings)
        {
            if (!AuthenEnabled)
            {
                return null;
            }

            string userName = UserName;
            string password = Password;

            // Thu tu uu tien authSource: Web.config -> chuoi ket noi -> admin.
            string authDatabase = AuthDatabase;
            if (String.IsNullOrWhiteSpace(authDatabase))
            {
                authDatabase = settings != null
                    && settings.Credential != null
                    && !String.IsNullOrWhiteSpace(settings.Credential.Source)
                        ? settings.Credential.Source
                        : "admin";
            }

            string mechanism = (AuthMechanism ?? "").Trim().ToUpperInvariant();

            switch (mechanism)
            {
                case "":
                case "DEFAULT":
                case "SCRAM":
                case "SCRAM-SHA-1":
                case "SCRAM-SHA-256":
                    // Driver tu thuong luong SCRAM-SHA-256 hoac SCRAM-SHA-1 voi server.
                    return MongoCredential.CreateCredential(authDatabase, userName, password);

                case "MONGODB-CR":
                    // Co che cu, chi con dung duoc voi MongoDB 3.x tro ve truoc.
                    return MongoCredential.CreateMongoCRCredential(authDatabase, userName, password);

                case "PLAIN":
                    // Xac thuc LDAP, user nam o $external.
                    return MongoCredential.CreatePlainCredential("$external", userName, password);

                case "GSSAPI":
                    // Kerberos. Mat khau co the de trong neu dung tai khoan cua tien trinh IIS.
                    return String.IsNullOrEmpty(password)
                        ? MongoCredential.CreateGssapiCredential(userName)
                        : MongoCredential.CreateGssapiCredential(userName, password);

                case "MONGODB-X509":
                    // Xac thuc bang chung chi, bat buoc phai bat SSL.
                    if (!UseSsl)
                    {
                        throw new ConfigurationErrorsException(
                            "Co che MONGODB-X509 yeu cau emr.MongoDB.UseSsl phai la true.");
                    }
                    return MongoCredential.CreateMongoX509Credential(userName);

                default:
                    throw new ConfigurationErrorsException(String.Format(
                        "Gia tri emr.MongoDB.AuthMechanism khong hop le: {0}. " +
                        "Chi chap nhan: rong, SCRAM-SHA-1, SCRAM-SHA-256, MONGODB-CR, PLAIN, GSSAPI, MONGODB-X509.",
                        AuthMechanism));
            }
        }

        /// <summary>
        /// Chuyển giá trị cấu hình write concern thành đối tượng WriteConcern.
        /// Chấp nhận majority hoặc một số nguyên là số node cần xác nhận.
        /// </summary>
        private static WriteConcern ParseWriteConcern(string value)
        {
            string wc = value.Trim();

            if (String.Equals(wc, "majority", StringComparison.OrdinalIgnoreCase))
            {
                return WriteConcern.WMajority;
            }

            int nodeCount;
            if (Int32.TryParse(wc, out nodeCount) && nodeCount >= 0)
            {
                return new WriteConcern(nodeCount);
            }

            throw new ConfigurationErrorsException(String.Format(
                "Gia tri emr.MongoDB.WriteConcern khong hop le: {0}. Chi chap nhan majority hoac mot so nguyen.",
                value));
        }

        /// <summary>
        /// Mô tả cấu hình kết nối để ghi log. Không bao giờ ghi mật khẩu ra log.
        /// </summary>
        public static string DescribeSettings(MongoClientSettings settings)
        {
            string servers = settings.Servers == null
                ? String.Empty
                : String.Join(",", settings.Servers.Select(s => s.ToString()));

            return String.Format(
                "Server={0}; Authen={1}; UserName={2}; AuthDatabase={3}; Mechanism={4}; Ssl={5}; ReplicaSet={6}; RetryWrites={7}; WriteConcern={8}",
                servers,
                settings.Credential != null ? "ON" : "OFF",
                settings.Credential != null ? settings.Credential.Username : "(khong co)",
                settings.Credential != null ? settings.Credential.Source : "(khong co)",
                String.IsNullOrWhiteSpace(AuthMechanism) ? "SCRAM (mac dinh)" : AuthMechanism,
                settings.UseSsl,
                String.IsNullOrWhiteSpace(settings.ReplicaSetName) ? "(standalone)" : settings.ReplicaSetName,
                settings.RetryWrites,
                settings.WriteConcern);
        }
    }
}
