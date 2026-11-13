using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.FileStorage.Entities
{
    public class EmrDocContent : Document
    {
        public long? EmrDocumentId { get; set; }
        [BsonRepresentation(BsonType.ObjectId)]
        public string FileId { get; set; }
        public string BucketName { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? ImageHeight { get; set; }
        public decimal? ImageWidth { get; set; }
        public int? NumOrder { get; set; }
    }
}
