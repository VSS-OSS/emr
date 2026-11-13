using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDevice
{
    partial class EmrDeviceTruncate : EntityBase
    {
        public EmrDeviceTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DEVICE>();
        }

        private BridgeDAO<EMR_DEVICE> bridgeDAO;

        public bool Truncate(EMR_DEVICE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_DEVICE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
