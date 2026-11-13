using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrDocumentPairRuleSO : StagingObjectBase
    {
        public EmrDocumentPairRuleSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT_PAIR_RULE, bool>>> listEmrDocumentPairRuleExpression = new List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT_PAIR_RULE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT_PAIR_RULE, bool>>> listVEmrDocumentPairRuleExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT_PAIR_RULE, bool>>>();
    }
}
