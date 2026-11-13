using System.Collections.Generic;

namespace EMR.SDO
{
    public class SignPositionByDocumentSDO
    {
        public List<string> DocumentCodes { get; set; }

        /// Label an tren mau bao cao (RepX, Excel...) de tim vi tri ky
        /// Neu truyen va tim thay trong PDF -> tinh vi tri ky tuong doi so voi label
        /// Neu khong truyen hoac khong tim thay -> lay vi tri goc
        public string LabelKey { get; set; }
    }
}
