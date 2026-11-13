using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrRelation
{
    partial class EmrRelationUpdate : EntityBase
    {
        public EmrRelationUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RELATION>();
        }

        private BridgeDAO<EMR_RELATION> bridgeDAO;

        public bool Update(EMR_RELATION data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_RELATION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
