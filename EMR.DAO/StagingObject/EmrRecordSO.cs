using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrRecordSO : StagingObjectBase
    {
        public EmrRecordSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_RECORD, bool>>> listEmrRecordExpression = new List<System.Linq.Expressions.Expression<Func<EMR_RECORD, bool>>>();
    }
}
