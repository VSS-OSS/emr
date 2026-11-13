using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrDevice
{
    partial class EmrDeviceCheck : EntityBase
    {
        public EmrDeviceCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DEVICE>();
        }

        private BridgeDAO<EMR_DEVICE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
