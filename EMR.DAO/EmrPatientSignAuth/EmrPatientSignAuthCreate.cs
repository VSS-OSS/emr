using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrPatientSignAuth
{
    partial class EmrPatientSignAuthCreate : EntityBase
    {
        public EmrPatientSignAuthCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_PATIENT_SIGN_AUTH>();
        }

        private BridgeDAO<EMR_PATIENT_SIGN_AUTH> bridgeDAO;

        public bool Create(EMR_PATIENT_SIGN_AUTH data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_PATIENT_SIGN_AUTH> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
