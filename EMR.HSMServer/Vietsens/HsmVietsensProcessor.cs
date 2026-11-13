using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using Inventec.Sign.Vietsensca;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.HSMServer.Vietsens
{
    class HsmVietsensProcessor : BusinessBase, IHSMServer
    {
        private SignProcessor signProcessor;
        private HSMData hSMData;

        internal HsmVietsensProcessor(CommonParam param, HSMData data)
            : base(param)
        {
            this.signProcessor = new SignProcessor();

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
            return this.signProcessor.GetCertificate(hSMData.Key, hSMData.Cmnd);
        }

        string IHSMServer.SignHash(string hashData)
        {
            if (String.IsNullOrWhiteSpace(hSMData.Key) || String.IsNullOrWhiteSpace(hSMData.Cmnd))
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSigner__KhongCoThongTinCKSHoacCMNND));
                Inventec.Common.Logging.LogSystem.Error("Khong co thong tin CKS hoac CMND " + Inventec.Common.Logging.LogUtil.TraceData("hSMData", hSMData));
                return null;
            }

            string rs = this.signProcessor.SignHash(hashData, hSMData.Key, hSMData.Cmnd);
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
            if (String.IsNullOrWhiteSpace(hSMData.Key) || String.IsNullOrWhiteSpace(hSMData.Cmnd))
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSigner__KhongCoThongTinCKSHoacCMNND));
                Inventec.Common.Logging.LogSystem.Error("Khong co thong tin CKS hoac CMND " + Inventec.Common.Logging.LogUtil.TraceData("hSMData", hSMData));
                return null;
            }

            string rs = this.signProcessor.SignXml(hashData, hSMData.Key, hSMData.Cmnd);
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
