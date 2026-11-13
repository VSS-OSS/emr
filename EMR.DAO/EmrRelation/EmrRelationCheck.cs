using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrRelation
{
    partial class EmrRelationCheck : EntityBase
    {
        public EmrRelationCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RELATION>();
        }

        private BridgeDAO<EMR_RELATION> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
