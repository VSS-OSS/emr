using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSigner
{
    partial class EmrSignerUpdate : EntityBase
    {
        public EmrSignerUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGNER>();
        }

        private BridgeDAO<EMR_SIGNER> bridgeDAO;

        public bool Update(EMR_SIGNER data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_SIGNER> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
