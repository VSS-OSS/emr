using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrViewer
{
    partial class EmrViewerUpdate : EntityBase
    {
        public EmrViewerUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_VIEWER>();
        }

        private BridgeDAO<EMR_VIEWER> bridgeDAO;

        public bool Update(EMR_VIEWER data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_VIEWER> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
