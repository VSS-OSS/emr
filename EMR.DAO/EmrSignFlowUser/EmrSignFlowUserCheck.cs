using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrSignFlowUser
{
    partial class EmrSignFlowUserCheck : EntityBase
    {
        public EmrSignFlowUserCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN_FLOW_USER>();
        }

        private BridgeDAO<EMR_SIGN_FLOW_USER> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
