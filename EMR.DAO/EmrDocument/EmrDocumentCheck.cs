using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrDocument
{
    partial class EmrDocumentCheck : EntityBase
    {
        public EmrDocumentCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT>();
        }

        private BridgeDAO<EMR_DOCUMENT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
