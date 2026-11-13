using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSignFlowUser
{
    partial class EmrSignFlowUserGet : EntityBase
    {
        public Dictionary<string, EMR_SIGN_FLOW_USER> GetDicByCode(EmrSignFlowUserSO search, CommonParam param)
        {
            Dictionary<string, EMR_SIGN_FLOW_USER> dic = new Dictionary<string, EMR_SIGN_FLOW_USER>();
            try
            {
                List<EMR_SIGN_FLOW_USER> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.SIGN_FLOW_USER_CODE))
                        {
                            dic.Add(item.SIGN_FLOW_USER_CODE, item);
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
