using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrDocumentScaned
{
    partial class EmrDocumentScanedCheck : EntityBase
    {
        public EmrDocumentScanedCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_SCANED>();
        }

        private BridgeDAO<EMR_DOCUMENT_SCANED> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
