using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using Inventec.Sign.IntrustCA;
using System;
using System.Collections.Generic;

namespace EMR.HSMServer.Intrust
{
    class HsmIntrustSignProcessor : BusinessBase, IHSMServer
    {
        private IntrustCAProcessor signProcessor;
        public HSMData hSMData;
        internal HsmIntrustSignProcessor(CommonParam param, HSMData data)
            : base(param)
        {
            this.signProcessor = new IntrustCAProcessor();

            if (data == null)
            {
                throw new Exception("Sai thong tin cua nguoi ky");
            }

            this.hSMData = data;
        }

        public bool CheckSignOffline(object[] data)
        {
            return false;
        }

        public string SignXml(string xmlData)
        {
            throw new NotImplementedException();
        }

        string IHSMServer.GetCertificate()
        {
            return this.signProcessor.GetCertificate(hSMData.HsmUserCode, hSMData.Password, hSMData.HsmUserCode);
        }

        string IHSMServer.SignHash(string hashData)
        {
            string rs = this.signProcessor.SignHash(hashData, hSMData.SecretKey);
            if (string.IsNullOrWhiteSpace(rs))
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
                Inventec.Common.Logging.LogSystem.Error("Ky so HSM that bai. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
                return null;
            }

            return rs;
        }

        //string IHSMServer.SignXml(string xmlData)
        //{
        //    if (String.IsNullOrWhiteSpace(hSMData.Key))
        //    {
        //        param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSigner__KhongCoThongTinCKSHoacCMNND));
        //        Inventec.Common.Logging.LogSystem.Error("Khong co thong tin CKS" + Inventec.Common.Logging.LogUtil.TraceData("hSMData", hSMData));
        //        return null;
        //    }

        //    //string rs = this.signProcessor.SignXml(xmlData, hSMData.Key);
        //    if (string.IsNullOrWhiteSpace(rs))
        //    {
        //        param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
        //        Inventec.Common.Logging.LogSystem.Error("Ky so HSM that bai. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
        //        return null;
        //    }

        //    return rs;
        //}
    }
}
