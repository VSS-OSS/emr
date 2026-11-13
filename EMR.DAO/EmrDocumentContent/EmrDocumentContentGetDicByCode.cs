using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocumentContent
{
    partial class EmrDocumentContentGet : EntityBase
    {
        public Dictionary<string, EMR_DOCUMENT_CONTENT> GetDicByCode(EmrDocumentContentSO search, CommonParam param)
        {
            Dictionary<string, EMR_DOCUMENT_CONTENT> dic = new Dictionary<string, EMR_DOCUMENT_CONTENT>();
            try
            {
                List<EMR_DOCUMENT_CONTENT> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item.DOCUMENT_CONTENT_CODE))
                        {
                            dic.Add(item.DOCUMENT_CONTENT_CODE, item);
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
