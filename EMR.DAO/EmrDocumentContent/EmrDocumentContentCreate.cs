using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrDocumentContent
{
    partial class EmrDocumentContentCreate : EntityBase
    {
        public EmrDocumentContentCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_CONTENT>();
        }

        private BridgeDAO<EMR_DOCUMENT_CONTENT> bridgeDAO;

        public bool Create(EMR_DOCUMENT_CONTENT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_DOCUMENT_CONTENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
