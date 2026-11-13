using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrDocumentPairRule
{
    partial class EmrDocumentPairRuleCheck : EntityBase
    {
        public EmrDocumentPairRuleCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_PAIR_RULE>();
        }

        private BridgeDAO<EMR_DOCUMENT_PAIR_RULE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
