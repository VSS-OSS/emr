using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrPatientCertificate
{
    partial class EmrPatientCertificateTruncate : EntityBase
    {
        public EmrPatientCertificateTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_PATIENT_CERTIFICATE>();
        }

        private BridgeDAO<EMR_PATIENT_CERTIFICATE> bridgeDAO;

        public bool Truncate(EMR_PATIENT_CERTIFICATE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_PATIENT_CERTIFICATE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
