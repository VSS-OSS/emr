using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrSign
{
    partial class EmrSignCheck : EntityBase
    {
        public EmrSignCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN>();
        }

        private BridgeDAO<EMR_SIGN> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
