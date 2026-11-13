using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrConfig
{
    partial class EmrConfigUpdate : EntityBase
    {
        public EmrConfigUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_CONFIG>();
        }

        private BridgeDAO<EMR_CONFIG> bridgeDAO;

        public bool Update(EMR_CONFIG data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_CONFIG> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
