using EMR.ConfigManager;
using EMR.HSMServer.CMC;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.HSMServer
{
    public class CertificateFactory
    {
        public static ICertServer GetProcessor(CommonParam param, CertificateData data, EmrSignCFG.HSMIntegrateOption type)
        {
            if (type == EmrSignCFG.HSMIntegrateOption.HSM_CMC)
            {
                return new HsmCmcCertProcessor(param, data);
            }
            return null;
        }
    }
}
