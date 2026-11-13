using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSignTemp
{
    partial class EmrSignTempTruncate : EntityBase
    {
        public EmrSignTempTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN_TEMP>();
        }

        private BridgeDAO<EMR_SIGN_TEMP> bridgeDAO;

        public bool Truncate(EMR_SIGN_TEMP data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_SIGN_TEMP> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
