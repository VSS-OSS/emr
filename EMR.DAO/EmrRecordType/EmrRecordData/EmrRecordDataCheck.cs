using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrRecordData
{
    partial class EmrRecordDataCheck : EntityBase
    {
        public EmrRecordDataCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RECORD_DATA>();
        }

        private BridgeDAO<EMR_RECORD_DATA> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
