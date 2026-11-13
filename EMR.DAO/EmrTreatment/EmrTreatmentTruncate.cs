using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrTreatment
{
    partial class EmrTreatmentTruncate : EntityBase
    {
        public EmrTreatmentTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_TREATMENT>();
        }

        private BridgeDAO<EMR_TREATMENT> bridgeDAO;

        public bool Truncate(EMR_TREATMENT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_TREATMENT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
