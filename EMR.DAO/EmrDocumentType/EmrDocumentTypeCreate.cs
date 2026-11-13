using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrDocumentType
{
    partial class EmrDocumentTypeCreate : EntityBase
    {
        public EmrDocumentTypeCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_TYPE>();
        }

        private BridgeDAO<EMR_DOCUMENT_TYPE> bridgeDAO;

        public bool Create(EMR_DOCUMENT_TYPE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_DOCUMENT_TYPE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
