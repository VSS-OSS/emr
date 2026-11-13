using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrVersion
{
    partial class EmrVersionCheck : EntityBase
    {
        public EmrVersionCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_VERSION>();
        }

        private BridgeDAO<EMR_VERSION> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
