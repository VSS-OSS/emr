using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocumentType
{
    partial class EmrDocumentTypeTruncate : EntityBase
    {
        public EmrDocumentTypeTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_TYPE>();
        }

        private BridgeDAO<EMR_DOCUMENT_TYPE> bridgeDAO;

        public bool Truncate(EMR_DOCUMENT_TYPE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_DOCUMENT_TYPE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
