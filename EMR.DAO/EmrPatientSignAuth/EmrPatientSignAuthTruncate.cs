using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrPatientSignAuth
{
    partial class EmrPatientSignAuthTruncate : EntityBase
    {
        public EmrPatientSignAuthTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_PATIENT_SIGN_AUTH>();
        }

        private BridgeDAO<EMR_PATIENT_SIGN_AUTH> bridgeDAO;

        public bool Truncate(EMR_PATIENT_SIGN_AUTH data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_PATIENT_SIGN_AUTH> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
