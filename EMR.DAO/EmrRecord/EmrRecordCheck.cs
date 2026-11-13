using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrRecord
{
    partial class EmrRecordCheck : EntityBase
    {
        public EmrRecordCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RECORD>();
        }

        private BridgeDAO<EMR_RECORD> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
