using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrDocument
{
    partial class EmrDocumentCreate : EntityBase
    {
        public EmrDocumentCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT>();
        }

        private BridgeDAO<EMR_DOCUMENT> bridgeDAO;

        public bool Create(EMR_DOCUMENT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_DOCUMENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
