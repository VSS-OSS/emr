using EMR.ConfigManager;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using Inventec.Sign.Bkavca;
using Inventec.Sign.Bkavca.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.HSMServer.BKAV
{
    class HsmBkavProcessor : BusinessBase, IHSMServer
    {
        private SignProcessor signBkavProcessor;
        private HSMData hSMData;

        internal HsmBkavProcessor(CommonParam param, HSMData data)
            : base(param)
        {
            if (CommonCFG.SYSTEM_CONNECTION_TIME_OUT > 0)
                this.signBkavProcessor = new SignProcessor(CommonCFG.SYSTEM_CONNECTION_TIME_OUT * 1000);
            else
                this.signBkavProcessor = new SignProcessor();

            if (data == null)
            {
                throw new Exception("Sai thong tin cau nguoi ky");
            }

            this.hSMData = data;
        }

        bool IHSMServer.CheckSignOffline(object[] data)
        {
            long? flowId = null;
            string loginname = null;
            Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => data), data));
            if (data != null && data.Count() >= 2)
            {
                foreach (var item in data)
                {
                    if (item != null && item.GetType() == typeof(long) && !flowId.HasValue)
                    {
                        flowId = (long)item;
                    }
                    else if (item != null && item.GetType() == typeof(string) && String.IsNullOrWhiteSpace(loginname))
                    {
                        loginname = (string)(item);
                    }
                }
            }

            if (CommonCFG.USING_OFFLINE_SIGN
                && !this.signBkavProcessor.IsReadySign
                && (flowId.HasValue || !String.IsNullOrWhiteSpace(loginname)))
            {
                return true;
            }
            else if (!this.signBkavProcessor.IsReadySign)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__KetNoiServerKyHSMThatBaiVuiLongLienHQuanTri);
                throw new Exception("IsReadySign is false");
            }

            return false;
        }

        string IHSMServer.GetCertificate()
        {
            return this.signBkavProcessor.GetCertificate(hSMData.Key, hSMData.Cmnd);
        }

        string IHSMServer.SignHash(string hashData)
        {
            ResponseData rs = this.signBkavProcessor.SignHash(hashData, hSMData.Key, hSMData.Cmnd);
            if (rs == null || !rs.status)
            {
                param.Messages.Add(rs != null ? rs.message : MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
                Inventec.Common.Logging.LogSystem.Error("Ky so HSM that bai. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
                return null;
            }
            return rs.dataResponse;
        }

        string IHSMServer.SignXml(string hashData)
        {
            ResponseData rs = this.signBkavProcessor.SignHash(hashData, hSMData.Key, hSMData.Cmnd);
            if (rs == null || !rs.status)
            {
                param.Messages.Add(rs != null ? rs.message : MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
                Inventec.Common.Logging.LogSystem.Error("Ky so HSM that bai. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
                return null;
            }
            return rs.dataResponse;
        }
    }
}
