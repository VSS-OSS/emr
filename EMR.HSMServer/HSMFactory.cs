using EMR.ConfigManager;
using EMR.EFMODEL.DataModels;
using EMR.HSMServer.BKAV;
using EMR.HSMServer.CERFILE;
using EMR.HSMServer.CMC;
using EMR.HSMServer.EasySign;
using EMR.HSMServer.ESignCloud;
using EMR.HSMServer.Intrust;
using EMR.HSMServer.VGCA;
using EMR.HSMServer.Vietel;
using EMR.HSMServer.VietRad;
using EMR.HSMServer.Vietsens;
using EMR.HSMServer.VinHsm;
using EMR.HSMServer.VNPT;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.HSMServer
{
    public class HSMFactory
    {
        public static IHSMServer GetProcessor(CommonParam param, HSMData data, EmrSignCFG.HSMIntegrateOption type)
        {
            if (type == EmrSignCFG.HSMIntegrateOption.HSM_BKAV)
            {
                return new HsmBkavProcessor(param, data);
            }
            else if (type == EmrSignCFG.HSMIntegrateOption.HSM_VIETRAD)
            {
                return new HsmVietradProcessor(param, data);
            }
            else if (type == EmrSignCFG.HSMIntegrateOption.HSM_VIETSENS)
            {
                return new HsmVietsensProcessor(param, data);
            }
            else if (type == EmrSignCFG.HSMIntegrateOption.HSM_EASYSIGN)
            {
                return new HsmEasySignProcessor(param, data);
            }
            else if (type == EmrSignCFG.HSMIntegrateOption.HSM_ESIGNCLOUD)
            {
                return new HsmESignCloudProcessor(param, data);
            }
            else if (type == EmrSignCFG.HSMIntegrateOption.HSM_VINHSM)
            {
                return new HsmVinHsmProcessor(param, data);
            }
            else if (type == EmrSignCFG.HSMIntegrateOption.HSM_VNPT)
            {
                return new HsmVnptProcessor(param, data);
            }
            else if (type == EmrSignCFG.HSMIntegrateOption.HSM_VGCA)
            {
                return new HsmVGCAProcessor(param, data);
            }
            else if (type == EmrSignCFG.HSMIntegrateOption.HSM_CMC)
            {
                return new HsmCmcProcessor(param, data);
            }
            else if (type == EmrSignCFG.HSMIntegrateOption.HSM_VIETELCA)
            {
                return new HsmVietelSignProcessor(param, data);
            }
            else if (type == EmrSignCFG.HSMIntegrateOption.HSM_INTRUSTCA)
            {
                return new HsmIntrustSignProcessor(param, data);
            }
            else if (type == EmrSignCFG.HSMIntegrateOption.HSM_CER)
            {
                return new HsmCerSignProcessor(param, data);
            }
            return null;
        }
    }
}
