using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.HSMServer
{
    public class CertificateData
    {
        public string Cmnd { get; set; }
        public string Key { get; set; }
    }

    public class CmcCertInfo
    {
        public string serialNumber { get; set; }
        public string subjectDn { get; set; }
        public string issuerDn { get; set; }
        public string signatureAlgorithm { get; set; }
        public long? validTo { get; set; }
        public string certBase64 { get; set; }
        public string status { get; set; }
        public string certAlias { get; set; }
    }
}
