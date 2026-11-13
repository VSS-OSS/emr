using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using Inventec.Sign.Vnpt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.HSMServer.VNPT
{
    class HsmVnptProcessor : BusinessBase, IHSMServer
    {
        private SignProcessor signProcessor;
        private HSMData hSMData;

        internal HsmVnptProcessor(CommonParam param, HSMData data)
            : base(param)
        {
            this.signProcessor = new SignProcessor(data.HsmUserCode, data.Password, data.SecretKey, data.Key);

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
            return this.signProcessor.GetCertificate(hSMData.Key);
        }

        string IHSMServer.SignHash(string hashData)
        {
            string rs = this.signProcessor.SignHash(hashData);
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
            string rs = this.signProcessor.SignHash(hashData);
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
