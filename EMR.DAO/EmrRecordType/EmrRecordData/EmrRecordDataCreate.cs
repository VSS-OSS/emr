using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrRecordData
{
    partial class EmrRecordDataCreate : EntityBase
    {
        public EmrRecordDataCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RECORD_DATA>();
        }

        private BridgeDAO<EMR_RECORD_DATA> bridgeDAO;

        public bool Create(EMR_RECORD_DATA data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_RECORD_DATA> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
