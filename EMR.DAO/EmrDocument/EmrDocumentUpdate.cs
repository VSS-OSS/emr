using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocument
{
    partial class EmrDocumentUpdate : EntityBase
    {
        public EmrDocumentUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT>();
        }

        private BridgeDAO<EMR_DOCUMENT> bridgeDAO;

        public bool Update(EMR_DOCUMENT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_DOCUMENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
