using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSignerFlow
{
    partial class EmrSignerFlowUpdate : EntityBase
    {
        public EmrSignerFlowUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGNER_FLOW>();
        }

        private BridgeDAO<EMR_SIGNER_FLOW> bridgeDAO;

        public bool Update(EMR_SIGNER_FLOW data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_SIGNER_FLOW> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
