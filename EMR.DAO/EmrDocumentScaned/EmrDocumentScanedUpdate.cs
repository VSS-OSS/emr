using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocumentScaned
{
    partial class EmrDocumentScanedUpdate : EntityBase
    {
        public EmrDocumentScanedUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_SCANED>();
        }

        private BridgeDAO<EMR_DOCUMENT_SCANED> bridgeDAO;

        public bool Update(EMR_DOCUMENT_SCANED data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_DOCUMENT_SCANED> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
