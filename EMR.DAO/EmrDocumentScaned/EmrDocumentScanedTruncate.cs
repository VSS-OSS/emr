using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocumentScaned
{
    partial class EmrDocumentScanedTruncate : EntityBase
    {
        public EmrDocumentScanedTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_SCANED>();
        }

        private BridgeDAO<EMR_DOCUMENT_SCANED> bridgeDAO;

        public bool Truncate(EMR_DOCUMENT_SCANED data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_DOCUMENT_SCANED> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
