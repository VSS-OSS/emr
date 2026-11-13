using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrOfflineSign
{
    partial class EmrOfflineSignTruncate : EntityBase
    {
        public EmrOfflineSignTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_OFFLINE_SIGN>();
        }

        private BridgeDAO<EMR_OFFLINE_SIGN> bridgeDAO;

        public bool Truncate(EMR_OFFLINE_SIGN data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_OFFLINE_SIGN> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
