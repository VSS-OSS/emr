using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrSignFlowUser
{
    partial class EmrSignFlowUserCreate : EntityBase
    {
        public EmrSignFlowUserCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN_FLOW_USER>();
        }

        private BridgeDAO<EMR_SIGN_FLOW_USER> bridgeDAO;

        public bool Create(EMR_SIGN_FLOW_USER data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_SIGN_FLOW_USER> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
