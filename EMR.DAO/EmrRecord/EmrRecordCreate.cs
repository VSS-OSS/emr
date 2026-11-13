using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrRecord
{
    partial class EmrRecordCreate : EntityBase
    {
        public EmrRecordCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RECORD>();
        }

        private BridgeDAO<EMR_RECORD> bridgeDAO;

        public bool Create(EMR_RECORD data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_RECORD> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
