using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSignOrder
{
    partial class EmrSignOrderUpdate : EntityBase
    {
        public EmrSignOrderUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN_ORDER>();
        }

        private BridgeDAO<EMR_SIGN_ORDER> bridgeDAO;

        public bool Update(EMR_SIGN_ORDER data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_SIGN_ORDER> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
