using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrDocumentPairRule
{
    partial class EmrDocumentPairRuleCreate : EntityBase
    {
        public EmrDocumentPairRuleCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_PAIR_RULE>();
        }

        private BridgeDAO<EMR_DOCUMENT_PAIR_RULE> bridgeDAO;

        public bool Create(EMR_DOCUMENT_PAIR_RULE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_DOCUMENT_PAIR_RULE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
