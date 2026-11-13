using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSignFlowUser
{
    partial class EmrSignFlowUserUpdate : EntityBase
    {
        public EmrSignFlowUserUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN_FLOW_USER>();
        }

        private BridgeDAO<EMR_SIGN_FLOW_USER> bridgeDAO;

        public bool Update(EMR_SIGN_FLOW_USER data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_SIGN_FLOW_USER> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
