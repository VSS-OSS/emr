using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocumentContent
{
    partial class EmrDocumentContentUpdate : EntityBase
    {
        public EmrDocumentContentUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_CONTENT>();
        }

        private BridgeDAO<EMR_DOCUMENT_CONTENT> bridgeDAO;

        public bool Update(EMR_DOCUMENT_CONTENT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_DOCUMENT_CONTENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
