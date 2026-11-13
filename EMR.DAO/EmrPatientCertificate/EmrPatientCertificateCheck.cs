using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrPatientCertificate
{
    partial class EmrPatientCertificateCheck : EntityBase
    {
        public EmrPatientCertificateCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_PATIENT_CERTIFICATE>();
        }

        private BridgeDAO<EMR_PATIENT_CERTIFICATE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
