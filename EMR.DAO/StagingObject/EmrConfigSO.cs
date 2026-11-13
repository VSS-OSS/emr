using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrConfigSO : StagingObjectBase
    {
        public EmrConfigSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_CONFIG, bool>>> listEmrConfigExpression = new List<System.Linq.Expressions.Expression<Func<EMR_CONFIG, bool>>>();
    }
}
