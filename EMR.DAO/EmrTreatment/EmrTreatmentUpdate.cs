using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrTreatment
{
    partial class EmrTreatmentUpdate : EntityBase
    {
        public EmrTreatmentUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_TREATMENT>();
        }

        private BridgeDAO<EMR_TREATMENT> bridgeDAO;

        public bool Update(EMR_TREATMENT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_TREATMENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
