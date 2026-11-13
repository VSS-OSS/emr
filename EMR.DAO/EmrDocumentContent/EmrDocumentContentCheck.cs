using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrDocumentContent
{
    partial class EmrDocumentContentCheck : EntityBase
    {
        public EmrDocumentContentCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_CONTENT>();
        }

        private BridgeDAO<EMR_DOCUMENT_CONTENT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
