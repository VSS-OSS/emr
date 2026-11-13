using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocumentPairRule
{
    partial class EmrDocumentPairRuleTruncate : EntityBase
    {
        public EmrDocumentPairRuleTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_PAIR_RULE>();
        }

        private BridgeDAO<EMR_DOCUMENT_PAIR_RULE> bridgeDAO;

        public bool Truncate(EMR_DOCUMENT_PAIR_RULE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_DOCUMENT_PAIR_RULE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
