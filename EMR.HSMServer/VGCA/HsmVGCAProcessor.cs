using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using Inventec.Sign.VGCA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.HSMServer.VGCA
{
    class HsmVGCAProcessor: BusinessBase, IHSMServer
    {
        private VGCAProcessor vgcaProcessor;
        private HSMData hSMData;

        internal HsmVGCAProcessor(CommonParam param, HSMData data)
            : base(param)
        {
            this.vgcaProcessor = new VGCAProcessor(data.HsmUserCode, data.Password, data.SecretKey);

            if (data == null)
            {
                throw new Exception("Sai thong tin cau nguoi ky");
            }

            this.hSMData = data;
        }

        bool IHSMServer.CheckSignOffline(object[] data)
        {
            return false;
        }

        string IHSMServer.GetCertificate()
        {
            return this.vgcaProcessor.GetCertificate();
        }

        string IHSMServer.SignHash(string hashData)
        {
            string rs = this.vgcaProcessor.SignHash(hashData);
            if (string.IsNullOrWhiteSpace(rs))
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
                Inventec.Common.Logging.LogSystem.Error("Ky so HSM that bai. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
                return null;
            }

            return rs;
        }

        string IHSMServer.SignXml(string hashData)
        {
            string rs = this.vgcaProcessor.SignHash(hashData);
            if (string.IsNullOrWhiteSpace(rs))
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
                Inventec.Common.Logging.LogSystem.Error("Ky so HSM that bai. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
                return null;
            }

            return rs;
        }
    }
}
