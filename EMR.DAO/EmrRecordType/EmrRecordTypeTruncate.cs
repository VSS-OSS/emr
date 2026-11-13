using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrRecordType
{
    partial class EmrRecordTypeTruncate : EntityBase
    {
        public EmrRecordTypeTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RECORD_TYPE>();
        }

        private BridgeDAO<EMR_RECORD_TYPE> bridgeDAO;

        public bool Truncate(EMR_RECORD_TYPE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_RECORD_TYPE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
