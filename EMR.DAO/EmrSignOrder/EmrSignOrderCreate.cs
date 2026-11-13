using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrSignOrder
{
    partial class EmrSignOrderCreate : EntityBase
    {
        public EmrSignOrderCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN_ORDER>();
        }

        private BridgeDAO<EMR_SIGN_ORDER> bridgeDAO;

        public bool Create(EMR_SIGN_ORDER data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_SIGN_ORDER> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
