using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrPatientCertificateSO : StagingObjectBase
    {
        public EmrPatientCertificateSO()
        {

        }

        public List<System.Linq.Expressions.Expression<Func<EMR_PATIENT_CERTIFICATE, bool>>> listEmrPatientCertificateExpression = new List<System.Linq.Expressions.Expression<Func<EMR_PATIENT_CERTIFICATE, bool>>>();
    }
}
