using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocumentPairRule
{
    partial class EmrDocumentPairRuleGet : EntityBase
    {
        public Dictionary<string, EMR_DOCUMENT_PAIR_RULE> GetDicByCode(EmrDocumentPairRuleSO search, CommonParam param)
        {
            Dictionary<string, EMR_DOCUMENT_PAIR_RULE> dic = new Dictionary<string, EMR_DOCUMENT_PAIR_RULE>();
            try
            {
                List<EMR_DOCUMENT_PAIR_RULE> listRecord = Get(search, param);
                if (listRecord != null)
                {
                    foreach (var item in listRecord)
                    {
                        if (!dic.ContainsKey(item._DOCUMENT_PAIR_RULE_CODE))
                        {
                            dic.Add(item._DOCUMENT_PAIR_RULE_CODE, item);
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
