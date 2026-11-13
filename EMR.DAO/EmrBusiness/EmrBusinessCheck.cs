using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrBusiness
{
    partial class EmrBusinessCheck : EntityBase
    {
        public EmrBusinessCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_BUSINESS>();
        }

        private BridgeDAO<EMR_BUSINESS> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
