using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSignTemp
{
    partial class EmrSignTempUpdate : EntityBase
    {
        public EmrSignTempUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN_TEMP>();
        }

        private BridgeDAO<EMR_SIGN_TEMP> bridgeDAO;

        public bool Update(EMR_SIGN_TEMP data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_SIGN_TEMP> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
