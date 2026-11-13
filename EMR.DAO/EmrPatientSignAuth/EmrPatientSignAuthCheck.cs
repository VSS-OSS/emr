using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrPatientSignAuth
{
    partial class EmrPatientSignAuthCheck : EntityBase
    {
        public EmrPatientSignAuthCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_PATIENT_SIGN_AUTH>();
        }

        private BridgeDAO<EMR_PATIENT_SIGN_AUTH> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
