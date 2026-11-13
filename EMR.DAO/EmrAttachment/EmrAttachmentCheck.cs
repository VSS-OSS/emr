using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrAttachment
{
    partial class EmrAttachmentCheck : EntityBase
    {
        public EmrAttachmentCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_ATTACHMENT>();
        }

        private BridgeDAO<EMR_ATTACHMENT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
