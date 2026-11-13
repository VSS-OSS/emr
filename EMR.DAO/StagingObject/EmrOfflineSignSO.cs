using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrOfflineSignSO : StagingObjectBase
    {
        public EmrOfflineSignSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_OFFLINE_SIGN, bool>>> listEmrOfflineSignExpression = new List<System.Linq.Expressions.Expression<Func<EMR_OFFLINE_SIGN, bool>>>();
    }
}
