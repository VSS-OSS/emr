using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrSignOrder
{
    partial class EmrSignOrderCheck : EntityBase
    {
        public EmrSignOrderCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN_ORDER>();
        }

        private BridgeDAO<EMR_SIGN_ORDER> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
