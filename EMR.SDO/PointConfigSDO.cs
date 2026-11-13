using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class PointConfigSDO
    {
        public float CoorXRectangle { get; set; }
        public float CoorYRectangle { get; set; }
        public int PageNumber { get; set; }
        public int MaxPageNumber { get; set; }
        public string TextString { get; set; }

        public string Signer { get; set; }
        public int? TypeDisplay { get; set; }
        public bool? IsDisplaySignature { get; set; }
        public int? SizeFont { get; set; }
        public float WidthRectangle { get; set; }
        public float HeightRectangle { get; set; }
        public int? TextPosition { get; set; }
    }
}
