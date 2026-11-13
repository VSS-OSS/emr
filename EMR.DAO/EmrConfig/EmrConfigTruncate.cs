using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrConfig
{
    partial class EmrConfigTruncate : EntityBase
    {
        public EmrConfigTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_CONFIG>();
        }

        private BridgeDAO<EMR_CONFIG> bridgeDAO;

        public bool Truncate(EMR_CONFIG data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_CONFIG> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
