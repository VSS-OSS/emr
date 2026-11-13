using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrRecordDataSO : StagingObjectBase
    {
        public EmrRecordDataSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_RECORD_DATA, bool>>> listEmrRecordDataExpression = new List<System.Linq.Expressions.Expression<Func<EMR_RECORD_DATA, bool>>>();
    }
}
