using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrPatientCertificate
{
    partial class EmrPatientCertificateUpdate : EntityBase
    {
        public EmrPatientCertificateUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_PATIENT_CERTIFICATE>();
        }

        private BridgeDAO<EMR_PATIENT_CERTIFICATE> bridgeDAO;

        public bool Update(EMR_PATIENT_CERTIFICATE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_PATIENT_CERTIFICATE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
