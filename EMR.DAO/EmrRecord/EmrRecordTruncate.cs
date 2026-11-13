using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrRecord
{
    partial class EmrRecordTruncate : EntityBase
    {
        public EmrRecordTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RECORD>();
        }

        private BridgeDAO<EMR_RECORD> bridgeDAO;

        public bool Truncate(EMR_RECORD data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_RECORD> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
