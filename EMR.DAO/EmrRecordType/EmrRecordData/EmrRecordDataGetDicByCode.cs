using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrRecordData
{
    partial class EmrRecordDataGet : EntityBase
    {
        public Dictionary<string, EMR_RECORD_DATA> GetDicByCode(EmrRecordDataSO search, CommonParam param)
        {
            Dictionary<string, EMR_RECORD_DATA> dic = new Dictionary<string, EMR_RECORD_DATA>();
            try
            {
                List<EMR_RECORD_DATA> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.RECORD_DATA_CODE))
                        {
                            dic.Add(item.RECORD_DATA_CODE, item);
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
