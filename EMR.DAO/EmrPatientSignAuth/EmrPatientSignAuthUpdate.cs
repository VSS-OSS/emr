using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrPatientSignAuth
{
    partial class EmrPatientSignAuthUpdate : EntityBase
    {
        public EmrPatientSignAuthUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_PATIENT_SIGN_AUTH>();
        }

        private BridgeDAO<EMR_PATIENT_SIGN_AUTH> bridgeDAO;

        public bool Update(EMR_PATIENT_SIGN_AUTH data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_PATIENT_SIGN_AUTH> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
