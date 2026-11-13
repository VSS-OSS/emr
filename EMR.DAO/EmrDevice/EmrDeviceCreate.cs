using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrDevice
{
    partial class EmrDeviceCreate : EntityBase
    {
        public EmrDeviceCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DEVICE>();
        }

        private BridgeDAO<EMR_DEVICE> bridgeDAO;

        public bool Create(EMR_DEVICE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_DEVICE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
