using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.TDO
{
    public class VersionTDO
    {
        public string DocumentCode { get; set; }
        public string Url { get; set; }
        public string Base64Data { get; set; }
        public string UrlXml { get; set; }
        public string Base64DataXml { get; set; }
        public string UrlJson { get; set; }
        public string Base64DataJson { get; set; }
    }
}
