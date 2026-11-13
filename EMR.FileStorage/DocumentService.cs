using EMR.FileStorage.Entities;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.FileStorage
{
    public class DocumentService
    {
        public IMongoDatabase _db { get; set; }
        private IMongoClient _client { get; set; }

        public DocumentService()
        {
            // Lay MongoClient dung chung, da ap thong tin xac thuc khai bao trong Web.config.
            _client = EMR.FileStorage.Base.MongoClientProvider.GetClient();
            _db = _client.GetDatabase("efilestorage");
        }

        public IMongoCollection<TDocument> GetCollection<TDocument>() where TDocument : IDocument
        {
            return _db.GetCollection<TDocument>(typeof(TDocument).Name);
        }

        public void AddOne<TDocument>(TDocument document) where TDocument : IDocument
        {
            FormatDocument(document);
            GetCollection<TDocument>().InsertOne(document);

        }

        public void AddMany<TDocument>(IEnumerable<TDocument> documents) where TDocument : IDocument
        {
            if (!documents.Any())
            {
                return;
            }
            foreach (var document in documents)
            {
                FormatDocument(document);
            }
            GetCollection<TDocument>().InsertMany(documents.ToList());
        }

        public TDocument GetById<TDocument>(string id, string partitionKey = null) where TDocument : IDocument
        {
            var filter = Builders<TDocument>.Filter.Eq("Id", id);
            return GetCollection<TDocument>().Find(filter).FirstOrDefault();
        }

        public TDocument GetOne<TDocument>(FilterDefinition<TDocument> filter) where TDocument : IDocument
        {
            return GetCollection<TDocument>().Find(filter).FirstOrDefault();
        }

        public bool Any<TDocument>(FilterDefinition<TDocument> filter) where TDocument : IDocument
        {
            var count = GetCollection<TDocument>().CountDocuments(filter);
            return (count > 0);
        }

        public List<TDocument> GetAll<TDocument>(FilterDefinition<TDocument> filter) where TDocument : IDocument
        {
            return GetCollection<TDocument>().Find(filter).ToList();
        }

        public long Count<TDocument>(FilterDefinition<TDocument> filter) where TDocument : IDocument
        {
            return GetCollection<TDocument>().Find(filter).CountDocuments();
        }

        public bool UpdateOne<TDocument>(TDocument modifiedDocument) where TDocument : IDocument
        {
            var updateRes = GetCollection<TDocument>().ReplaceOne(x => x.Id == modifiedDocument.Id, modifiedDocument);
            return true;
        }

        public long UpdateOne<TDocument>(FilterDefinition<TDocument> filter, UpdateDefinition<TDocument> update) where TDocument : IDocument
        {
            var options = new FindOneAndUpdateOptions<TDocument>();
            var updateRes = GetCollection<TDocument>().FindOneAndUpdate(filter, update, options);
            return 0;
        }

        public bool UpdateMany<TDocument>(FilterDefinition<TDocument> filter, UpdateDefinition<TDocument> update) where TDocument : IDocument
        {
            DateTime now = DateTime.Now;
            var updateRes = GetCollection<TDocument>().UpdateMany(filter, update);
            return updateRes.IsAcknowledged;
        }

        public long DeleteOne<TDocument>(TDocument document) where TDocument : IDocument
        {
            return GetCollection<TDocument>().DeleteOne(x => x.Id == document.Id).DeletedCount;
        }

        public long DeleteOne<TDocument>(FilterDefinition<TDocument> filter) where TDocument : IDocument
        {
            return GetCollection<TDocument>().DeleteOne(filter).DeletedCount;
        }

        public long DeleteMany<TDocument>(IEnumerable<TDocument> documents) where TDocument : IDocument
        {
            if (!documents.Any())
            {
                return 0;
            }
            var idsTodelete = documents.Select(e => e.Id).ToArray();
            return GetCollection<TDocument>().DeleteMany(x => idsTodelete.Contains(x.Id)).DeletedCount;
        }

        public long DeleteMany<TDocument>(FilterDefinition<TDocument> filter) where TDocument : IDocument
        {
            return GetCollection<TDocument>().DeleteMany(filter).DeletedCount;
        }


        public TProjection ProjectOne<TDocument, TProjection>(FilterDefinition<TDocument> filter, ProjectionDefinition<TDocument, TProjection> projection)
            where TDocument : IDocument
            where TProjection : class
        {
            var rs = GetCollection<TDocument>()
                 .Find(filter)
                 .Project(projection)
                 .FirstOrDefault();
            return rs;
        }

        public List<TProjection> ProjectMany<TDocument, TProjection>(FilterDefinition<TDocument> filter, ProjectionDefinition<TDocument, TProjection> projection)
            where TDocument : IDocument
            where TProjection : class
        {
            return GetCollection<TDocument>()
                .Find(filter)
                .Project(projection)
                .ToList();
        }

        public List<TDocument> GetPaginated<TDocument>(FilterDefinition<TDocument> filter, int skipNumber = 0, int takeNumber = 50) where TDocument : IDocument
        {
            return GetCollection<TDocument>().Find(filter).Skip(skipNumber).Limit(takeNumber).ToList();
        }

        public List<TDocument> GetSortPaginated<TDocument>(FilterDefinition<TDocument> filter, SortDefinition<TDocument> sortDefinition, int skipNumber = 0, int takeNumber = 50) where TDocument : IDocument
        {
            return GetCollection<TDocument>().Find(filter).Sort(sortDefinition).Skip(skipNumber).Limit(takeNumber).ToList();
        }

        private void FormatDocument<TDocument>(TDocument document) where TDocument : IDocument
        {
            if (document == null)
            {
                throw new ArgumentNullException(typeof(TDocument).Name);
            }
            if (string.IsNullOrWhiteSpace(document.Id))
            {
                document.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            }
        }


    }
}
