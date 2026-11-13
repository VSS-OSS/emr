using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrPointSignSDO
    {
        public float CoorXRectangle { get; set; }
        public float CoorYRectangle { get; set; }
        public int PageNumber { get; set; }
        public int MaxPageNumber { get; set; }

        public float? WidthRectangle { get; set; }
        public float? HeightRectangle { get; set; }
        public int? TextPosition { get; set; }
        public int? TypeDisplay { get; set; }
        public int? SizeFont { get; set; }

        public bool? IsDisplaySignature { get; set; }

        public string FormatRectangleText { get; set; }

        public int? Alignment { get; set; }
        public bool? IsBold { get; set; }
        public bool? IsItalic { get; set; }
        public bool? IsUnderlined { get; set; }
        public string FontName { get; set; }

    }
}
