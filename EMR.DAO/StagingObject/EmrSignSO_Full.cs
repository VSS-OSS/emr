using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrSignSO : StagingObjectBase
    {
        public EmrSignSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_SIGN, bool>>> listEmrSignExpression = new List<System.Linq.Expressions.Expression<Func<EMR_SIGN, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_EMR_SIGN, bool>>> listVEmrSignExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_SIGN, bool>>>();
    }
}
