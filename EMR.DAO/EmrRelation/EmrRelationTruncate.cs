using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrRelation
{
    partial class EmrRelationTruncate : EntityBase
    {
        public EmrRelationTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RELATION>();
        }

        private BridgeDAO<EMR_RELATION> bridgeDAO;

        public bool Truncate(EMR_RELATION data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_RELATION> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
