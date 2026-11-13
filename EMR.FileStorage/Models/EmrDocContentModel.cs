using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.FileStorage.Models
{
    public class EmrDocContentModel
    {
        public string Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdateAt { get; set; }
        public long? EmrDocumentId { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? ImageHeight { get; set; }
        public decimal? ImageWidth { get; set; }
        public int? NumOrder { get; set; }
        public byte[] ImageContent { get; set; }
    }
}
