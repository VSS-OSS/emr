using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocumentGroup
{
    partial class EmrDocumentGroupTruncate : EntityBase
    {
        public EmrDocumentGroupTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_GROUP>();
        }

        private BridgeDAO<EMR_DOCUMENT_GROUP> bridgeDAO;

        public bool Truncate(EMR_DOCUMENT_GROUP data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_DOCUMENT_GROUP> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
