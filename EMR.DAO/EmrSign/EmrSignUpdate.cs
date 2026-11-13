using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSign
{
    partial class EmrSignUpdate : EntityBase
    {
        public EmrSignUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN>();
        }

        private BridgeDAO<EMR_SIGN> bridgeDAO;

        public bool Update(EMR_SIGN data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_SIGN> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
