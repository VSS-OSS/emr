using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrSign
{
    partial class EmrSignCreate : EntityBase
    {
        public EmrSignCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN>();
        }

        private BridgeDAO<EMR_SIGN> bridgeDAO;

        public bool Create(EMR_SIGN data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_SIGN> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
