using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSignFlowUser
{
    partial class EmrSignFlowUserTruncate : EntityBase
    {
        public EmrSignFlowUserTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN_FLOW_USER>();
        }

        private BridgeDAO<EMR_SIGN_FLOW_USER> bridgeDAO;

        public bool Truncate(EMR_SIGN_FLOW_USER data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_SIGN_FLOW_USER> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
