using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using Inventec.Sign.VinHsmca;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.HSMServer.VinHsm
{
    class HsmVinHsmProcessor : BusinessBase, IHSMServer
    {
        private SignProcessor signProcessor;
        private HSMData hSMData;
        internal HsmVinHsmProcessor(CommonParam param, HSMData data)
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
            Inventec.Common.Logging.LogSystem.Info("HsmVinHsmProcessor.GetCertificate()");
            return this.signProcessor.GetCertificate(hSMData.Id, hSMData.Key);
        }

        string IHSMServer.SignHash(string hashData)
        {
            Inventec.Common.Logging.LogSystem.Info("HsmVinHsmProcessor.SignHash()");
            string result = null;
            if (String.IsNullOrWhiteSpace(hSMData.Key) || String.IsNullOrWhiteSpace(hSMData.Id))
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSigner__KhongCoThongTinDinhDanhNguoiKyHoacMatMaKhoa));
                Inventec.Common.Logging.LogSystem.Error("Khong co thong tin dinh danh nguoi ky hoac mat ma khoa" + Inventec.Common.Logging.LogUtil.TraceData("hSMData", hSMData));
                return null;
            }

            SignResponseData rs = this.signProcessor.SignHash(hashData, hSMData.Id, hSMData.Key);
            if (rs == null)
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
                Inventec.Common.Logging.LogSystem.Error("Ky so HSM that bai. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
                return null;
            }
            else if (rs.Success)
            {
                result = rs.ResponseData;
            }
            else
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
                Inventec.Common.Logging.LogSystem.Error("Ky so HSM that bai. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
                return null;
            }

            return result;
        }

        string IHSMServer.SignXml(string hashData)
        {
            Inventec.Common.Logging.LogSystem.Info("HsmVinHsmProcessor.SignXml()");
            string result = null;
            if (String.IsNullOrWhiteSpace(hSMData.Key) || String.IsNullOrWhiteSpace(hSMData.Id))
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSigner__KhongCoThongTinDinhDanhNguoiKyHoacMatMaKhoa));
                Inventec.Common.Logging.LogSystem.Error("Khong co thong tin dinh danh nguoi ky hoac mat ma khoa" + Inventec.Common.Logging.LogUtil.TraceData("hSMData", hSMData));
                return null;
            }

            SignResponseData rs = this.signProcessor.SignHash(hashData, hSMData.Id, hSMData.Key);
            if (rs == null)
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
                Inventec.Common.Logging.LogSystem.Error("Ky so HSM that bai. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
                return null;
            }
            else if (rs.Success)
            {
                result = rs.ResponseData;
            }
            else
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
                Inventec.Common.Logging.LogSystem.Error("Ky so HSM that bai. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
                return null;
            }

            return result;
        }
    }
}
