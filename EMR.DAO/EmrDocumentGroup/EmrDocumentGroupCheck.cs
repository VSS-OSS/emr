using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrDocumentGroup
{
    partial class EmrDocumentGroupCheck : EntityBase
    {
        public EmrDocumentGroupCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_GROUP>();
        }

        private BridgeDAO<EMR_DOCUMENT_GROUP> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
