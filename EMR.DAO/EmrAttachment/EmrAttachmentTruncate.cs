using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrAttachment
{
    partial class EmrAttachmentTruncate : EntityBase
    {
        public EmrAttachmentTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_ATTACHMENT>();
        }

        private BridgeDAO<EMR_ATTACHMENT> bridgeDAO;

        public bool Truncate(EMR_ATTACHMENT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_ATTACHMENT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
