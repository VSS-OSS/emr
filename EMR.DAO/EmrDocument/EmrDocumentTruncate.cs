using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocument
{
    partial class EmrDocumentTruncate : EntityBase
    {
        public EmrDocumentTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT>();
        }

        private BridgeDAO<EMR_DOCUMENT> bridgeDAO;

        public bool Truncate(EMR_DOCUMENT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_DOCUMENT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
