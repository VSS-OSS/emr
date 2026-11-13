using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocumentType
{
    partial class EmrDocumentTypeUpdate : EntityBase
    {
        public EmrDocumentTypeUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_TYPE>();
        }

        private BridgeDAO<EMR_DOCUMENT_TYPE> bridgeDAO;

        public bool Update(EMR_DOCUMENT_TYPE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_DOCUMENT_TYPE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
