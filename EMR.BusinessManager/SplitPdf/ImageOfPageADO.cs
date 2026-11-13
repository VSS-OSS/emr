using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.SplitPdf
{
    public class ImageOfPageADO
    {
        // Methods
        public ImageOfPageADO() { }

        // Properties          
        public byte[] ImageContent { get; set; }
        public float Height { get; set; }
        public float Width { get; set; }
        public int PageNumber { get; set; }
    }
}
