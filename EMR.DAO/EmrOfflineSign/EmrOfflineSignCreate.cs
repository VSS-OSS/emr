using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrOfflineSign
{
    partial class EmrOfflineSignCreate : EntityBase
    {
        public EmrOfflineSignCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_OFFLINE_SIGN>();
        }

        private BridgeDAO<EMR_OFFLINE_SIGN> bridgeDAO;

        public bool Create(EMR_OFFLINE_SIGN data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_OFFLINE_SIGN> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
