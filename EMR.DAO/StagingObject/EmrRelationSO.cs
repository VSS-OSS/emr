using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrRelationSO : StagingObjectBase
    {
        public EmrRelationSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_RELATION, bool>>> listEmrRelationExpression = new List<System.Linq.Expressions.Expression<Func<EMR_RELATION, bool>>>();
    }
}
