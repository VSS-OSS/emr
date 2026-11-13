using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrDocumentGroup
{
    partial class EmrDocumentGroupCreate : EntityBase
    {
        public EmrDocumentGroupCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_GROUP>();
        }

        private BridgeDAO<EMR_DOCUMENT_GROUP> bridgeDAO;

        public bool Create(EMR_DOCUMENT_GROUP data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_DOCUMENT_GROUP> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
