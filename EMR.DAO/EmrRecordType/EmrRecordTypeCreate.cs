using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrRecordType
{
    partial class EmrRecordTypeCreate : EntityBase
    {
        public EmrRecordTypeCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_RECORD_TYPE>();
        }

        private BridgeDAO<EMR_RECORD_TYPE> bridgeDAO;

        public bool Create(EMR_RECORD_TYPE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_RECORD_TYPE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
