using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrFlow
{
    partial class EmrFlowCheck : EntityBase
    {
        public EmrFlowCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_FLOW>();
        }

        private BridgeDAO<EMR_FLOW> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
