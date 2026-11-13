using EMR.FileStorage.Entities;
using EMR.FileStorage.Models;
using Inventec.Common.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.GridFS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.FileStorage
{
    public class EmrDocContentService
    {
        public IMongoDatabase _db { get; set; }
        private IMongoClient _client { get; set; }

        public EmrDocContentService()
        {
            // Lay MongoClient dung chung, da ap thong tin xac thuc khai bao trong Web.config.
            _client = EMR.FileStorage.Base.MongoClientProvider.GetClient();
            _db = _client.GetDatabase("emr_storage");
        }

        private IMongoCollection<TDocument> GetCollection<TDocument>() where TDocument : IDocument
        {
            return _db.GetCollection<TDocument>(typeof(TDocument).Name);
        }

        public bool DeleteByDocumentId(long documentId)
        {
            var filter = Builders<EmrDocContent>.Filter.AnyEq("EmrDocumentId", documentId);
            var collection = GetCollection<EmrDocContent>();
            var countDelete = collection.DeleteMany(filter).DeletedCount;
            LogSystem.Debug("DeleteByDocumentId. Count: " + countDelete);
            return true;
        }

        public bool CreateContent(string bucketName, List<EmrDocContentModel> contents)
        {
            GridFSBucket bucket = new GridFSBucket(_db, new GridFSBucketOptions
            {
                BucketName = bucketName
            });
            List<EmrDocContent> lstContent = new List<EmrDocContent>();

            foreach (var item in contents)
            {
                EmrDocContent con = new EmrDocContent();
                con.EmrDocumentId = item.EmrDocumentId;
                con.BucketName = bucketName;
                con.Height = item.Height;
                con.ImageHeight = item.ImageHeight;
                con.ImageWidth = item.ImageWidth;
                con.NumOrder = item.NumOrder;
                con.Width = item.Width;
                string filename = Guid.NewGuid().ToString() + ".jpg";
                var fileId = bucket.UploadFromBytes(filename, item.ImageContent);
                con.FileId = fileId.ToString();
                lstContent.Add(con);
            }

            var collection = GetCollection<EmrDocContent>();
            collection.InsertMany(lstContent);

            return true;
        }

        public List<EmrDocContentModel> GetContentByDocumentId(long documentId)
        {
            List<EmrDocContentModel> results = new List<EmrDocContentModel>();
            var filter = Builders<EmrDocContent>.Filter.Eq("EmrDocumentId", documentId);
            var collection = GetCollection<EmrDocContent>();
            List<EmrDocContent> lstContent = collection.Find(filter).ToList();
            if (lstContent.Any())
            {
                GridFSBucket bucket = new GridFSBucket(_db, new GridFSBucketOptions
                {
                    BucketName = lstContent.First().BucketName
                });

                foreach (var item in lstContent)
                {
                    EmrDocContentModel model = new EmrDocContentModel
                    {
                        CreatedAt = item.CreatedAt,
                        EmrDocumentId = item.EmrDocumentId,
                        Height = item.Height,
                        Id = item.Id,
                        ImageHeight = item.ImageHeight,
                        ImageWidth = item.ImageWidth,
                        NumOrder = item.NumOrder,
                        UpdateAt = item.UpdateAt,
                        Width = item.Width
                    };

                    if (!string.IsNullOrWhiteSpace(item.FileId))
                    {
                        model.ImageContent = bucket.DownloadAsBytes(item.FileId);
                    }

                    results.Add(model);
                }
            }
            return results;
        }

        public List<EmrDocContentModel> GetContentByDocumentIds(List<long> documentIds)
        {
            List<EmrDocContentModel> results = new List<EmrDocContentModel>();
            var filter = Builders<EmrDocContent>.Filter.In("EmrDocumentId", documentIds);
            var collection = GetCollection<EmrDocContent>();
            List<EmrDocContent> lstContent = collection.Find(filter).ToList();
            if (lstContent.Any())
            {
                GridFSBucket bucket = new GridFSBucket(_db, new GridFSBucketOptions
                {
                    BucketName = lstContent.First().BucketName
                });

                foreach (var item in lstContent)
                {
                    EmrDocContentModel model = new EmrDocContentModel
                    {
                        CreatedAt = item.CreatedAt,
                        EmrDocumentId = item.EmrDocumentId,
                        Height = item.Height,
                        Id = item.Id,
                        ImageHeight = item.ImageHeight,
                        ImageWidth = item.ImageWidth,
                        NumOrder = item.NumOrder,
                        UpdateAt = item.UpdateAt,
                        Width = item.Width
                    };

                    if (!string.IsNullOrWhiteSpace(item.FileId))
                    {
                        var id = ObjectId.Parse(item.FileId);
                        model.ImageContent = bucket.DownloadAsBytes(id);
                    }

                    results.Add(model);
                }
            }
            return results;
        }

    }
}
