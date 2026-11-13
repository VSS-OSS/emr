using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrViewerSO : StagingObjectBase
    {
        public EmrViewerSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_VIEWER, bool>>> listEmrViewerExpression = new List<System.Linq.Expressions.Expression<Func<EMR_VIEWER, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_EMR_VIEWER, bool>>> listVEmrViewerExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_VIEWER, bool>>>();
    }
}
