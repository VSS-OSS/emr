using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrDocumentType
{
    partial class EmrDocumentTypeCheck : EntityBase
    {
        public EmrDocumentTypeCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_TYPE>();
        }

        private BridgeDAO<EMR_DOCUMENT_TYPE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
