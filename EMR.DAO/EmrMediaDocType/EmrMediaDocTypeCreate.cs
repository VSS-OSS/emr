using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrMediaDocType
{
    partial class EmrMediaDocTypeCreate : EntityBase
    {
        public EmrMediaDocTypeCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_MEDIA_DOC_TYPE>();
        }

        private BridgeDAO<EMR_MEDIA_DOC_TYPE> bridgeDAO;

        public bool Create(EMR_MEDIA_DOC_TYPE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_MEDIA_DOC_TYPE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
