using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrAttachment
{
    partial class EmrAttachmentCreate : EntityBase
    {
        public EmrAttachmentCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_ATTACHMENT>();
        }

        private BridgeDAO<EMR_ATTACHMENT> bridgeDAO;

        public bool Create(EMR_ATTACHMENT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_ATTACHMENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
