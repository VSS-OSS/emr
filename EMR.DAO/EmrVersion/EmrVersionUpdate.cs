using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrVersion
{
    partial class EmrVersionUpdate : EntityBase
    {
        public EmrVersionUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_VERSION>();
        }

        private BridgeDAO<EMR_VERSION> bridgeDAO;

        public bool Update(EMR_VERSION data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_VERSION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
