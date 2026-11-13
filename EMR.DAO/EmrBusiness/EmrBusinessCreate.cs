using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrBusiness
{
    partial class EmrBusinessCreate : EntityBase
    {
        public EmrBusinessCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_BUSINESS>();
        }

        private BridgeDAO<EMR_BUSINESS> bridgeDAO;

        public bool Create(EMR_BUSINESS data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_BUSINESS> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
