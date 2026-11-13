using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrTreatmentSO : StagingObjectBase
    {
        public EmrTreatmentSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_TREATMENT, bool>>> listEmrTreatmentExpression = new List<System.Linq.Expressions.Expression<Func<EMR_TREATMENT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_EMR_TREATMENT, bool>>> listEmrTreatmentVExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_TREATMENT, bool>>>();
    }
}
