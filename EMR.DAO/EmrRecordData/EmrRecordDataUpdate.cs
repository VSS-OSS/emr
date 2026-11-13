using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrRecordData
{
    partial class EmrRecordDataUpdate : EntityBase
    {
        public EmrRecordDataUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RECORD_DATA>();
        }

        private BridgeDAO<EMR_RECORD_DATA> bridgeDAO;

        public bool Update(EMR_RECORD_DATA data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_RECORD_DATA> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
