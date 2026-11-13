using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrRecordTypeSO : StagingObjectBase
    {
        public EmrRecordTypeSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_RECORD_TYPE, bool>>> listEmrRecordTypeExpression = new List<System.Linq.Expressions.Expression<Func<EMR_RECORD_TYPE, bool>>>();
    }
}
