using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrFlow
{
    partial class EmrFlowCreate : EntityBase
    {
        public EmrFlowCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_FLOW>();
        }

        private BridgeDAO<EMR_FLOW> bridgeDAO;

        public bool Create(EMR_FLOW data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_FLOW> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
