using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrRecord
{
    partial class EmrRecordUpdate : EntityBase
    {
        public EmrRecordUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RECORD>();
        }

        private BridgeDAO<EMR_RECORD> bridgeDAO;

        public bool Update(EMR_RECORD data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_RECORD> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
