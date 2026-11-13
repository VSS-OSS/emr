using EMR.ApiConsumerManager;
using EMR.ConfigManager;
using EMR.EFMODEL.DataModels;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EMR.BusinessManager.Sync.EmrCloud
{
    class SignerCreate : BusinessBase
    {
        internal SignerCreate()
            : base()
        {

        }

        internal SignerCreate(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(EMR_SIGNER rawData)
        {
            try
            {
                if (IsNotNull(rawData)
                    && rawData.IS_SYNC_CLOUD != EMR.UTILITY.Constant.IS_TRUE
                    && (!String.IsNullOrWhiteSpace(rawData.MEDI_ORG_CODE) || !String.IsNullOrWhiteSpace(CommonCFG.EMR_CLOUD_MEDI_ORG_CODE)))
                {
                    if (String.IsNullOrWhiteSpace(rawData.MEDI_ORG_CODE))
                    {
                        rawData.MEDI_ORG_CODE = CommonCFG.EMR_CLOUD_MEDI_ORG_CODE;
                    }
                    var apiresult = ApiConsumerWrapperStore.EmrConsumerWrapper.Post<bool>(true, "api/EmrSigner/Create", param, rawData);
                    if (!apiresult)
                    {
                        Inventec.Common.Logging.LogSystem.Error("tao du lieu EMR_SIGNER that bai!");
                        Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => rawData), rawData));
                        Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param));
                    }
                    else
                    {
                        string sql = "UPDATE EMR_SIGNER SET IS_SYNC_CLOUD = :param1 WHERE ID = :param2";
                        if (!EMR.DAO.Base.DAOWorker.SqlDAO.Execute(sql, EMR.UTILITY.Constant.IS_TRUE, rawData.ID))
                        {
                            Inventec.Common.Logging.LogSystem.Error("cap nhat du lieu IS_SYNC_CLOUD cho EMR_SIGNER that bai!");
                            Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => apiresult), apiresult));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
            return true;
        }
    }
}
