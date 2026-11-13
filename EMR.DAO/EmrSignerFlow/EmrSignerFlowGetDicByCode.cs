using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSignerFlow
{
    partial class EmrSignerFlowGet : EntityBase
    {
        public Dictionary<string, EMR_SIGNER_FLOW> GetDicByCode(EmrSignerFlowSO search, CommonParam param)
        {
            Dictionary<string, EMR_SIGNER_FLOW> dic = new Dictionary<string, EMR_SIGNER_FLOW>();
            try
            {
                List<EMR_SIGNER_FLOW> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.SIGNER_FLOW_CODE))
                        {
                            dic.Add(item.SIGNER_FLOW_CODE, item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param), LogType.Error);
                LogSystem.Error(ex);
                dic.Clear();
            }
            return dic;
        }
    }
}
