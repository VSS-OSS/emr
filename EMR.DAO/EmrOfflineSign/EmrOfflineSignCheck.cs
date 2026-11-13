using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrOfflineSign
{
    partial class EmrOfflineSignCheck : EntityBase
    {
        public EmrOfflineSignCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_OFFLINE_SIGN>();
        }

        private BridgeDAO<EMR_OFFLINE_SIGN> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
