using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrBusinessSO : StagingObjectBase
    {
        public EmrBusinessSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_BUSINESS, bool>>> listEmrBusinessExpression = new List<System.Linq.Expressions.Expression<Func<EMR_BUSINESS, bool>>>();
    }
}
