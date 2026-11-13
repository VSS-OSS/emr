using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSigner
{
    partial class EmrSignerTruncate : EntityBase
    {
        public EmrSignerTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGNER>();
        }

        private BridgeDAO<EMR_SIGNER> bridgeDAO;

        public bool Truncate(EMR_SIGNER data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_SIGNER> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
