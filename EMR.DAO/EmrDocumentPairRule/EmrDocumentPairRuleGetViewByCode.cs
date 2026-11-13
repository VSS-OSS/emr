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
        public V_EMR_DOCUMENT_PAIR_RULE GetViewByCode(string code, EmrDocumentPairRuleSO search)
        {
            V_EMR_DOCUMENT_PAIR_RULE result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.V_EMR_DOCUMENT_PAIR_RULE.AsQueryable().Where(p => p._DOCUMENT_PAIR_RULE_CODE == code);
                        if (search.listVEmrDocumentPairRuleExpression != null && search.listVEmrDocumentPairRuleExpression.Count > 0)
                        {
                            foreach (var item in search.listVEmrDocumentPairRuleExpression)
                            {
                                query = query.Where(item);
                            }
                        }
                        result = query.SingleOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => code), code) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search), LogType.Error);
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
