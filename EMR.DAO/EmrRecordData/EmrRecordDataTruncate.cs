using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrRecordData
{
    partial class EmrRecordDataTruncate : EntityBase
    {
        public EmrRecordDataTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RECORD_DATA>();
        }

        private BridgeDAO<EMR_RECORD_DATA> bridgeDAO;

        public bool Truncate(EMR_RECORD_DATA data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_RECORD_DATA> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
