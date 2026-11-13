using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrSignOrderSO : StagingObjectBase
    {
        public EmrSignOrderSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_SIGN_ORDER, bool>>> listEmrSignOrderExpression = new List<System.Linq.Expressions.Expression<Func<EMR_SIGN_ORDER, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_EMR_SIGN_ORDER, bool>>> listVEmrSignOrderExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_SIGN_ORDER, bool>>>();
    }
}
