using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocumentGroup
{
    partial class EmrDocumentGroupUpdate : EntityBase
    {
        public EmrDocumentGroupUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_GROUP>();
        }

        private BridgeDAO<EMR_DOCUMENT_GROUP> bridgeDAO;

        public bool Update(EMR_DOCUMENT_GROUP data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_DOCUMENT_GROUP> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
