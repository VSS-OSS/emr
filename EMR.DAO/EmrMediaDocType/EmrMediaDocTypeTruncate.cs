using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrMediaDocType
{
    partial class EmrMediaDocTypeTruncate : EntityBase
    {
        public EmrMediaDocTypeTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_MEDIA_DOC_TYPE>();
        }

        private BridgeDAO<EMR_MEDIA_DOC_TYPE> bridgeDAO;

        public bool Truncate(EMR_MEDIA_DOC_TYPE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_MEDIA_DOC_TYPE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
