using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSignOrder
{
    partial class EmrSignOrderTruncate : EntityBase
    {
        public EmrSignOrderTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN_ORDER>();
        }

        private BridgeDAO<EMR_SIGN_ORDER> bridgeDAO;

        public bool Truncate(EMR_SIGN_ORDER data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_SIGN_ORDER> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
