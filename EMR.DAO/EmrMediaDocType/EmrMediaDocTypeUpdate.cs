using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrMediaDocType
{
    partial class EmrMediaDocTypeUpdate : EntityBase
    {
        public EmrMediaDocTypeUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_MEDIA_DOC_TYPE>();
        }

        private BridgeDAO<EMR_MEDIA_DOC_TYPE> bridgeDAO;

        public bool Update(EMR_MEDIA_DOC_TYPE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_MEDIA_DOC_TYPE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
