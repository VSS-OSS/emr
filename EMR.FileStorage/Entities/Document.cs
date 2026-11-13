using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.FileStorage.Entities
{
    public class Document : IDocument
    {
        public Document()
        {
            Id = ObjectId.GenerateNewId().ToString();
            CreatedAt = DateTime.Now;
            UpdateAt = CreatedAt;
        }

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdateAt { get; set; }
    }
}
