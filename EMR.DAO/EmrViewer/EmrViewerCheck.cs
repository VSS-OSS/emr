using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrViewer
{
    partial class EmrViewerCheck : EntityBase
    {
        public EmrViewerCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_VIEWER>();
        }

        private BridgeDAO<EMR_VIEWER> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
