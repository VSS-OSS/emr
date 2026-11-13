using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrPatientCertificate
{
    partial class EmrPatientCertificateCreate : EntityBase
    {
        public EmrPatientCertificateCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_PATIENT_CERTIFICATE>();
        }

        private BridgeDAO<EMR_PATIENT_CERTIFICATE> bridgeDAO;

        public bool Create(EMR_PATIENT_CERTIFICATE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_PATIENT_CERTIFICATE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
