using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDevice
{
    partial class EmrDeviceUpdate : EntityBase
    {
        public EmrDeviceUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DEVICE>();
        }

        private BridgeDAO<EMR_DEVICE> bridgeDAO;

        public bool Update(EMR_DEVICE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_DEVICE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
