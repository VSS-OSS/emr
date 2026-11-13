using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrMediaDocType
{
    partial class EmrMediaDocTypeGet : EntityBase
    {
        public Dictionary<string, EMR_MEDIA_DOC_TYPE> GetDicByCode(EmrMediaDocTypeSO search, CommonParam param)
        {
            Dictionary<string, EMR_MEDIA_DOC_TYPE> dic = new Dictionary<string, EMR_MEDIA_DOC_TYPE>();
            try
            {
                List<EMR_MEDIA_DOC_TYPE> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.MEDIA_DOC_TYPE_CODE))
                        {
                            dic.Add(item.MEDIA_DOC_TYPE_CODE, item);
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
