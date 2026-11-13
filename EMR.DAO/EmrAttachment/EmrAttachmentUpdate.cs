using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrAttachment
{
    partial class EmrAttachmentUpdate : EntityBase
    {
        public EmrAttachmentUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_ATTACHMENT>();
        }

        private BridgeDAO<EMR_ATTACHMENT> bridgeDAO;

        public bool Update(EMR_ATTACHMENT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_ATTACHMENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
