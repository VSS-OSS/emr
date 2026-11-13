using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrRelation
{
    partial class EmrRelationCreate : EntityBase
    {
        public EmrRelationCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RELATION>();
        }

        private BridgeDAO<EMR_RELATION> bridgeDAO;

        public bool Create(EMR_RELATION data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_RELATION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
