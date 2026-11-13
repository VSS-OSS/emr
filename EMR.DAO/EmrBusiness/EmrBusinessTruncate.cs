using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrBusiness
{
    partial class EmrBusinessTruncate : EntityBase
    {
        public EmrBusinessTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_BUSINESS>();
        }

        private BridgeDAO<EMR_BUSINESS> bridgeDAO;

        public bool Truncate(EMR_BUSINESS data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_BUSINESS> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
