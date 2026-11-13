using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrConfig
{
    partial class EmrConfigCreate : EntityBase
    {
        public EmrConfigCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_CONFIG>();
        }

        private BridgeDAO<EMR_CONFIG> bridgeDAO;

        public bool Create(EMR_CONFIG data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_CONFIG> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
