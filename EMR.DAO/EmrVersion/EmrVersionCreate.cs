using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrVersion
{
    partial class EmrVersionCreate : EntityBase
    {
        public EmrVersionCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_VERSION>();
        }

        private BridgeDAO<EMR_VERSION> bridgeDAO;

        public bool Create(EMR_VERSION data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_VERSION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
