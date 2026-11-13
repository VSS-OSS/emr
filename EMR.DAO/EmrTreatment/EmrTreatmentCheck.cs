using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrTreatment
{
    partial class EmrTreatmentCheck : EntityBase
    {
        public EmrTreatmentCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_TREATMENT>();
        }

        private BridgeDAO<EMR_TREATMENT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
