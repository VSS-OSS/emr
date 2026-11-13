using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrFlow
{
    partial class EmrFlowUpdate : EntityBase
    {
        public EmrFlowUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_FLOW>();
        }

        private BridgeDAO<EMR_FLOW> bridgeDAO;

        public bool Update(EMR_FLOW data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_FLOW> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
