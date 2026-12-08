using EMR.FileStorage.Base;
using Inventec.Common.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.GridFS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace EMR.FileStorage
{
    /// <summary>Thong tin mot file trong GridFS do tool chuyen kho luu tru tao ra.</summary>
    public class StorageMigrateGridFsFile
    {
        public string Id { get; set; }
        public string FileName { get; set; }
        public long Length { get; set; }

        /// <summary>URL vat ly cu (vd \Upload2\EMR\202004\000000016289\x.pdf). Null neu file khong do tool tao.</summary>
        public string LegacyUrl { get; set; }
        public string Sha256 { get; set; }
        public string TreatmentCode { get; set; }
    }

    /// <summary>
    /// Ghi / tra cuu file trong GridFS phuc vu chuyen file EMR tu o dia FSS sang MongoDB.
    ///
    /// QUAN TRONG: file phai duoc ghi vao DUNG database + bucket ma FSS doc (fss.Api.MongoDB.DatabaseName,
    /// bucket mac dinh "fs"), vi sau khi doi URL sang ObjectId, EMR van tai file qua FSS (api/File/Download).
    /// Ben goi bat buoc doi soat lai bang cach tai qua FSS truoc khi doi URL.
    ///
    /// Moi file ghi kem metadata:
    ///   source       = EMR_STORAGE_MIGRATE (de phan biet voi file FSS tu ghi)
    ///   clientCode   = EMR
    ///   legacyUrl    = URL vat ly cu
    ///   treatmentCode, sha256, length, migratedTime
    /// Nho legacyUrl ma chay lai khong sinh ban trung va hoan tac duoc.
    /// </summary>
    public class StorageMigrateGridFsService
    {
        public const string SOURCE = "EMR_STORAGE_MIGRATE";

        private const string META_SOURCE = "metadata.source";
        private const string META_LEGACY_URL = "metadata.legacyUrl";

        private readonly GridFSBucket _bucket;

        /// <param name="connectionName">Ten connection string trong Web.config (mac dinh Mongodb).</param>
        /// <param name="databaseName">Database ma FSS dung de luu GridFS.</param>
        /// <param name="bucketName">Bucket GridFS (FSS dung bucket mac dinh "fs").</param>
        public StorageMigrateGridFsService(string connectionName, string databaseName, string bucketName)
        {
            if (String.IsNullOrWhiteSpace(databaseName))
            {
                throw new ConfigurationErrorsException("Chua khai bao ten database MongoDB cho chuyen kho luu tru.");
            }

            if (String.IsNullOrWhiteSpace(connectionName))
            {
                connectionName = MongoClientProvider.CONNECTION_STRING_NAME;
            }

            ConnectionStringSettings entry = ConfigurationManager.ConnectionStrings[connectionName];
            if (entry == null || String.IsNullOrWhiteSpace(entry.ConnectionString))
            {
                throw new ConfigurationErrorsException(String.Format(
                    "Chua khai bao connection string ten '{0}' trong section connectionStrings cua Web.config.", connectionName));
            }

            IMongoClient client = MongoClientProvider.GetClient(entry.ConnectionString);
            IMongoDatabase database = client.GetDatabase(databaseName.Trim());
            _bucket = new GridFSBucket(database, new GridFSBucketOptions
            {
                BucketName = String.IsNullOrWhiteSpace(bucketName) ? "fs" : bucketName.Trim()
            });
        }

        /// <summary>Tim file da chuyen theo URL vat ly cu. Tra ve ban moi nhat, hoac null.</summary>
        public StorageMigrateGridFsFile FindByLegacyUrl(string legacyUrl)
        {
            if (String.IsNullOrWhiteSpace(legacyUrl))
            {
                return null;
            }

            FilterDefinition<GridFSFileInfo> filter = Builders<GridFSFileInfo>.Filter.And(
                Builders<GridFSFileInfo>.Filter.Eq(META_SOURCE, SOURCE),
                Builders<GridFSFileInfo>.Filter.Eq(META_LEGACY_URL, legacyUrl));

            GridFSFindOptions options = new GridFSFindOptions
            {
                Sort = Builders<GridFSFileInfo>.Sort.Descending(o => o.UploadDateTime),
                Limit = 1
            };

            GridFSFileInfo info = _bucket.Find(filter, options).ToList().FirstOrDefault();
            return ToModel(info);
        }

        /// <summary>Tim file theo ObjectId (24 ky tu hex). Tra ve null neu khong co hoac id khong hop le.</summary>
        public StorageMigrateGridFsFile FindById(string id)
        {
            ObjectId objectId;
            if (String.IsNullOrWhiteSpace(id) || !ObjectId.TryParse(id.Trim(), out objectId))
            {
                return null;
            }

            FilterDefinition<GridFSFileInfo> filter = Builders<GridFSFileInfo>.Filter.Eq("_id", objectId);
            GridFSFileInfo info = _bucket.Find(filter).ToList().FirstOrDefault();
            return ToModel(info);
        }

        /// <summary>Ghi file vao GridFS kem metadata. Tra ve ObjectId dang chuoi.</summary>
        public string Upload(string fileName, byte[] content, string legacyUrl, string treatmentCode, string sha256)
        {
            BsonDocument metadata = new BsonDocument
            {
                { "source", SOURCE },
                { "clientCode", "EMR" },
                { "legacyUrl", legacyUrl ?? "" },
                { "treatmentCode", treatmentCode ?? "" },
                { "sha256", sha256 ?? "" },
                { "length", content != null ? content.LongLength : 0L },
                { "migratedTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
            };

            ObjectId id = _bucket.UploadFromBytes(fileName, content ?? new byte[0], new GridFSUploadOptions { Metadata = metadata });
            LogSystem.Info(String.Format("StorageMigrate: da ghi GridFS. id={0}; legacyUrl={1}; treatment={2}; bytes={3}; sha256={4}",
                id, legacyUrl, treatmentCode, content != null ? content.LongLength : 0L, sha256));
            return id.ToString();
        }

        /// <summary>
        /// Xoa mot file GridFS. Chi dung de don file vua ghi khi doi soat that bai,
        /// va chi xoa file co metadata.source = EMR_STORAGE_MIGRATE.
        /// </summary>
        public bool DeleteMigrated(string id)
        {
            try
            {
                StorageMigrateGridFsFile file = FindById(id);
                if (file == null || file.LegacyUrl == null)
                {
                    LogSystem.Warn("StorageMigrate: tu choi xoa GridFS vi khong phai file do tool tao. id=" + id);
                    return false;
                }

                _bucket.Delete(ObjectId.Parse(id));
                LogSystem.Info("StorageMigrate: da xoa file GridFS doi soat that bai. id=" + id);
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private static StorageMigrateGridFsFile ToModel(GridFSFileInfo info)
        {
            if (info == null)
            {
                return null;
            }

            StorageMigrateGridFsFile result = new StorageMigrateGridFsFile();
            result.Id = info.Id.ToString();
            result.FileName = info.Filename;
            result.Length = info.Length;

            BsonDocument meta = info.Metadata;
            if (meta != null && meta.Contains("source") && meta["source"].IsString && meta["source"].AsString == SOURCE)
            {
                result.LegacyUrl = GetString(meta, "legacyUrl");
                result.Sha256 = GetString(meta, "sha256");
                result.TreatmentCode = GetString(meta, "treatmentCode");
            }

            return result;
        }

        private static string GetString(BsonDocument doc, string name)
        {
            BsonValue value;
            return doc.TryGetValue(name, out value) && value != null && value.IsString ? value.AsString : null;
        }
    }
}
