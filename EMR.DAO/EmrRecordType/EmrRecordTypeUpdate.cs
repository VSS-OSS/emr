using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrRecordType
{
    partial class EmrRecordTypeUpdate : EntityBase
    {
        public EmrRecordTypeUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RECORD_TYPE>();
        }

        private BridgeDAO<EMR_RECORD_TYPE> bridgeDAO;

        public bool Update(EMR_RECORD_TYPE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_RECORD_TYPE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
