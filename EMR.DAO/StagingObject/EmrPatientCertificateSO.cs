using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrPatientSignAuthSO : StagingObjectBase
    {
        public EmrPatientSignAuthSO()
        {

        }

        public List<System.Linq.Expressions.Expression<Func<EMR_PATIENT_SIGN_AUTH, bool>>> listEmrPatientSignAuthExpression = new List<System.Linq.Expressions.Expression<Func<EMR_PATIENT_SIGN_AUTH, bool>>>();
    }
}
