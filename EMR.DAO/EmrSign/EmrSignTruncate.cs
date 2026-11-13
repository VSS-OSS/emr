using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSign
{
    partial class EmrSignTruncate : EntityBase
    {
        public EmrSignTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN>();
        }

        private BridgeDAO<EMR_SIGN> bridgeDAO;

        public bool Truncate(EMR_SIGN data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_SIGN> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
