using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocumentContent
{
    partial class EmrDocumentContentTruncate : EntityBase
    {
        public EmrDocumentContentTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_CONTENT>();
        }

        private BridgeDAO<EMR_DOCUMENT_CONTENT> bridgeDAO;

        public bool Truncate(EMR_DOCUMENT_CONTENT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_DOCUMENT_CONTENT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
