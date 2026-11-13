using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrViewer
{
    partial class EmrViewerTruncate : EntityBase
    {
        public EmrViewerTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_VIEWER>();
        }

        private BridgeDAO<EMR_VIEWER> bridgeDAO;

        public bool Truncate(EMR_VIEWER data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_VIEWER> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
