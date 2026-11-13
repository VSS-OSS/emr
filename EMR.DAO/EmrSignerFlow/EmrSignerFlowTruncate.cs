using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSignerFlow
{
    partial class EmrSignerFlowTruncate : EntityBase
    {
        public EmrSignerFlowTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGNER_FLOW>();
        }

        private BridgeDAO<EMR_SIGNER_FLOW> bridgeDAO;

        public bool Truncate(EMR_SIGNER_FLOW data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_SIGNER_FLOW> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
