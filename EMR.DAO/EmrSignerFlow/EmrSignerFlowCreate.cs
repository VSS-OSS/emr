using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrSignerFlow
{
    partial class EmrSignerFlowCreate : EntityBase
    {
        public EmrSignerFlowCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGNER_FLOW>();
        }

        private BridgeDAO<EMR_SIGNER_FLOW> bridgeDAO;

        public bool Create(EMR_SIGNER_FLOW data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_SIGNER_FLOW> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
