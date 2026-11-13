using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrSignFlowUserSO : StagingObjectBase
    {
        public EmrSignFlowUserSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_SIGN_FLOW_USER, bool>>> listEmrSignFlowUserExpression = new List<System.Linq.Expressions.Expression<Func<EMR_SIGN_FLOW_USER, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_EMR_SIGN_FLOW_USER, bool>>> listVEmrSignFlowUserExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_SIGN_FLOW_USER, bool>>>();
    }
}
