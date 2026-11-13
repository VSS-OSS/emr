using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrSignerSDO
    {
        public EMR_SIGNER EmrSigner { get; set; }
        public string ImgBase64Data { get; set; }
    }
}
