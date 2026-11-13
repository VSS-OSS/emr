using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrOfflineSign
{
    partial class EmrOfflineSignUpdate : EntityBase
    {
        public EmrOfflineSignUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_OFFLINE_SIGN>();
        }

        private BridgeDAO<EMR_OFFLINE_SIGN> bridgeDAO;

        public bool Update(EMR_OFFLINE_SIGN data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_OFFLINE_SIGN> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
