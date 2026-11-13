using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrBusiness
{
    partial class EmrBusinessUpdate : EntityBase
    {
        public EmrBusinessUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_BUSINESS>();
        }

        private BridgeDAO<EMR_BUSINESS> bridgeDAO;

        public bool Update(EMR_BUSINESS data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_BUSINESS> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
