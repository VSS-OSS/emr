using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrSignerFlow
{
    partial class EmrSignerFlowCheck : EntityBase
    {
        public EmrSignerFlowCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGNER_FLOW>();
        }

        private BridgeDAO<EMR_SIGNER_FLOW> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
