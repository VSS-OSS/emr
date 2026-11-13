using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using Inventec.Sign.ESignCloudca;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.HSMServer.ESignCloud
{
    class HsmESignCloudProcessor : BusinessBase, IHSMServer
    {
        private SignProcessor signProcessor;
        private HSMData hSMData;
        internal HsmESignCloudProcessor(CommonParam param, HSMData data)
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
            return this.signProcessor.GetCertificate(hSMData.Key);
        }

        string IHSMServer.SignHash(string hashData)
        {
            string result = null;
            if (String.IsNullOrWhiteSpace(hSMData.Key) || String.IsNullOrWhiteSpace(hSMData.Id))
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSigner__KhongCoThongTinDinhDanhNguoiKyHoacMatMaKhoa));
                Inventec.Common.Logging.LogSystem.Error("Khong co thong tin dinh danh nguoi ky hoac mat ma khoa" + Inventec.Common.Logging.LogUtil.TraceData("hSMData", hSMData));
                return null;
            }

            SignResponseData rs = this.signProcessor.SignHash(hashData, hSMData.Key, hSMData.Id);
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
            else if (rs.apiFailType == APIFailType.InvalidAuthorizationCode)
            {
                BugUtil.SetBugCode(param, EMR.LibraryBug.Bug.Enum.EmrSign__LoiXacThucThongTinMaChuKy);
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__ThongTinMaChuKyKhongChinhXac));
                Inventec.Common.Logging.LogSystem.Error("Loi xac thuc thong tin ma chu ky. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
                return null;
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
            string result = null;
            if (String.IsNullOrWhiteSpace(hSMData.Key) || String.IsNullOrWhiteSpace(hSMData.Id))
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSigner__KhongCoThongTinDinhDanhNguoiKyHoacMatMaKhoa));
                Inventec.Common.Logging.LogSystem.Error("Khong co thong tin dinh danh nguoi ky hoac mat ma khoa" + Inventec.Common.Logging.LogUtil.TraceData("hSMData", hSMData));
                return null;
            }

            SignResponseData rs = this.signProcessor.SignHash(hashData, hSMData.Key, hSMData.Id);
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
            else if (rs.apiFailType == APIFailType.InvalidAuthorizationCode)
            {
                BugUtil.SetBugCode(param, EMR.LibraryBug.Bug.Enum.EmrSign__LoiXacThucThongTinMaChuKy);
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__ThongTinMaChuKyKhongChinhXac));
                Inventec.Common.Logging.LogSystem.Error("Loi xac thuc thong tin ma chu ky. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
                return null;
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
