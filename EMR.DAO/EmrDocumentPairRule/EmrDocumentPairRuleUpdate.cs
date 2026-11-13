using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocumentPairRule
{
    partial class EmrDocumentPairRuleUpdate : EntityBase
    {
        public EmrDocumentPairRuleUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_PAIR_RULE>();
        }

        private BridgeDAO<EMR_DOCUMENT_PAIR_RULE> bridgeDAO;

        public bool Update(EMR_DOCUMENT_PAIR_RULE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_DOCUMENT_PAIR_RULE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
