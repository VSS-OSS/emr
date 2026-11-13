using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrRecordType
{
    partial class EmrRecordTypeCheck : EntityBase
    {
        public EmrRecordTypeCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RECORD_TYPE>();
        }

        private BridgeDAO<EMR_RECORD_TYPE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
