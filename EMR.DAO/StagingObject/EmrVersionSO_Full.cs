using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrVersionSO : StagingObjectBase
    {
        public EmrVersionSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_VERSION, bool>>> listEmrVersionExpression = new List<System.Linq.Expressions.Expression<Func<EMR_VERSION, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_EMR_VERSION, bool>>> listVEmrVersionExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_VERSION, bool>>>();
    }
}
