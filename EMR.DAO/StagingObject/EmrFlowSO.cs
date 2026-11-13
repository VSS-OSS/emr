using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrFlowSO : StagingObjectBase
    {
        public EmrFlowSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_FLOW, bool>>> listEmrFlowExpression = new List<System.Linq.Expressions.Expression<Func<EMR_FLOW, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_EMR_FLOW, bool>>> listVEmrFlowExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_FLOW, bool>>>();
    }
}
