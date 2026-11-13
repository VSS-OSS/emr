using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System.Security.Cryptography;
using System.Configuration;
using System.Linq;
using System.Collections.Generic;

namespace EMR.HSMServer.CERFILE
{
    public class HsmCerSignProcessor : BusinessBase, IHSMServer
    {
        private X509Certificate2 _currentCertificate;
        private HSMData _data;
        private AsymmetricKeyParameter _privateKeyBouncy;

        internal HsmCerSignProcessor(CommonParam param, HSMData data)
            : base(param)
        {
            _data = data;
        }

        public bool CheckSignOffline(object[] data)
        {
            //Inventec.Common.Logging.LogSystem.Info(string.Format("CheckSignOffline called. data={0}", data != null ? string.Join(",", data) : "null"));
            return false;
        }

        public string GetCertificate()
        {
            Inventec.Common.Logging.LogSystem.Info("GetCertificate called.");

            _currentCertificate = GetCertificateFromSoftFile(_data.Key, _data.Cmnd);
            if (_currentCertificate == null)
            {
                Inventec.Common.Logging.LogSystem.Error("Failed to get certificate from file.");
            }

            return _currentCertificate != null ? Convert.ToBase64String(_currentCertificate.RawData) : null;
        }

        private X509Certificate2 GetCertificateFromSoftFile(string serial, string cmnd, string email = null, string phone = null, string p12Path = null, string p12Password = null)
        {
            X509Certificate2 result = null;
            try
            {
                // 1. Tìm trong Windows Certificate Store
                //result = GetBySerial(serial, StoreName.AddressBook, StoreLocation.LocalMachine);
                //if (result != null)
                //{
                //    return result;
                //}

                //result = GetBySerial(serial, StoreName.My, StoreLocation.LocalMachine);
                //if (result != null)
                //{
                //    return result;
                //}

                //tìm trong đường dẫn
                if (string.IsNullOrEmpty(p12Path))
                {
                    var folder = ConfigurationManager.AppSettings["CertFolderPath"];
                    if (!string.IsNullOrEmpty(folder) && !string.IsNullOrEmpty(cmnd))
                    {
                        var subFolder = Path.Combine(folder, cmnd);
                        var fileName = cmnd.EndsWith(".pfx", StringComparison.OrdinalIgnoreCase)
                            ? cmnd
                            : cmnd + ".pfx";

                        p12Path = Path.Combine(subFolder, fileName);
                    }
                    if (string.IsNullOrEmpty(p12Password))
                    {
                        p12Password = ConfigurationManager.AppSettings["CertPassWord"];
                    }
                    if (!string.IsNullOrEmpty(p12Path) && File.Exists(p12Path))
                    {
                        LogSystem.Info(string.Format("Đang load certificate từ file: {0}", p12Path));
                        //var certFromFile = new X509Certificate2(p12Path, p12Password, X509KeyStorageFlags.Exportable);
                        var certFromFile = new System.Security.Cryptography.X509Certificates.X509Certificate2(
                            p12Path,
                            p12Password,
                            X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet
                        );
                        LogSystem.Info("Certificate loaded from file.");
                        return certFromFile;
                    }
                    else
                    {
                        LogSystem.Error(string.Format("Không tìm thấy file chứng thư số tại: {0}", p12Path));
                    }
                    LogSystem.Error("Không tìm thấy chứng thư số trong store và file.");
                }
                return null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(string.Format("Lỗi khi lấy certificate: {0}", ex.Message));
                return null;
            }
        }

        private X509Certificate2 GetBySerial(string serial, StoreName storeName = StoreName.My, StoreLocation storeLocation = StoreLocation.CurrentUser, bool validOnly = false, bool requirePrivateKey = false)
        {
            if (String.IsNullOrEmpty(serial))
            {
                throw new ArgumentNullException("serial");
            }
            X509Store store = null;
            try
            {
                store = new X509Store(storeName, storeLocation);
                store.Open(OpenFlags.ReadOnly);
                return store.Certificates
                            .Find(X509FindType.FindBySerialNumber, serial, validOnly)
                            .Cast<X509Certificate2>()
                            .Where(c => requirePrivateKey ? c.HasPrivateKey : true)
                            .FirstOrDefault();
            }
            finally
            {
                if (store != null)
                {
                    store.Close();
                }
            }
        }

        public string SignXml(string xmlData)
        {
            return xmlData;
        }

        public string SignHash(string hashData)
        {
            Inventec.Common.Logging.LogSystem.Info(string.Format("SignHash called. hashData={0}", hashData));

            if (_currentCertificate == null)
            {
                _currentCertificate = GetCertificateFromSoftFile(_data.Key, _data.Cmnd);
            }

            if (_currentCertificate != null)
            {
                Inventec.Common.Logging.LogSystem.Info(string.Format("GetCertificateFromSoftFile result: {0}", _currentCertificate != null));
                Inventec.Common.Logging.LogSystem.Info(string.Format("Certificate HasPrivateKey: {0}", _currentCertificate.HasPrivateKey));
            }

            if (_currentCertificate != null && _currentCertificate.HasPrivateKey)
            {
                RSACryptoServiceProvider rsa = (RSACryptoServiceProvider)_currentCertificate.PrivateKey;
                if (rsa != null)
                {
                    byte[] dataBytes = Convert.FromBase64String(hashData);
                    byte[] signedBytes = rsa.SignHash(dataBytes, CryptoConfig.MapNameToOID("SHA256"));
                    return Convert.ToBase64String(signedBytes);
                }
            }

            return null;
        }

        private X509Certificate2 LoadCertificateFromFile()
        {
            try
            {
                string folderPath = ConfigurationManager.AppSettings["CertFolderPath"];
                if (string.IsNullOrEmpty(folderPath)) return null;

                string certFolder = Path.Combine(folderPath, _data.Cmnd);
                string cerPath = Path.Combine(certFolder, _data.Cmnd + ".cer");
                string keyPath = Path.Combine(certFolder, _data.Cmnd + ".key");

                if (!File.Exists(cerPath) || !File.Exists(keyPath))
                {
                    LogSystem.Error(string.Format("Không tìm thấy file CER hoặc KEY tại {0}", certFolder));
                    return null;
                }

                var certParser = new Org.BouncyCastle.X509.X509CertificateParser();
                var cert = certParser.ReadCertificate(File.ReadAllBytes(cerPath));
                _privateKeyBouncy = LoadPrivateKeyAuto(keyPath);

                var x509 = new X509Certificate2(cert.GetEncoded());
                LogSystem.Info("LoadCertificateFromFile: Tải chứng thư thành công từ .cer + .key");
                return x509;
            }
            catch (Exception ex)
            {
                LogSystem.Error("LoadCertificateFromFile: Lỗi khi đọc CER + KEY: " + ex.Message);
                return null;
            }
        }

        private X509Certificate2 LoadFromP12File(string p12Path, string password)
        {
            using (var fs = new FileStream(p12Path, FileMode.Open, FileAccess.Read))
            {
                var store = new Pkcs12Store(fs, password.ToCharArray());
                string alias = store.Aliases.Cast<string>().FirstOrDefault(a => store.IsKeyEntry(a));

                if (alias == null)
                    throw new Exception("Không tìm thấy khóa riêng trong file .p12");

                var keyEntry = store.GetKey(alias);
                _privateKeyBouncy = keyEntry.Key;

                var certEntry = store.GetCertificate(alias);
                var cert = new X509Certificate2(certEntry.Certificate.GetEncoded());
                return cert;
            }
        }

        private AsymmetricKeyParameter LoadPrivateKeyAuto(string keyPath)
        {
            string keyText = File.ReadAllText(keyPath).Trim();

            if (keyText.StartsWith("-----BEGIN"))
            {
                using (var reader = new StringReader(keyText))
                {
                    var pemReader = new PemReader(reader);
                    var obj = pemReader.ReadObject();

                    if (obj is AsymmetricCipherKeyPair)
                    {
                        return ((AsymmetricCipherKeyPair)obj).Private;
                    }
                    else if (obj is AsymmetricKeyParameter)
                    {
                        return (AsymmetricKeyParameter)obj;
                    }
                    else
                    {
                        throw new InvalidOperationException("Unsupported PEM key format.");
                    }
                }
            }
            else
            {
                byte[] derBytes = File.ReadAllBytes(keyPath);
                return PrivateKeyFactory.CreateKey(derBytes);
            }
        }
    }
}
