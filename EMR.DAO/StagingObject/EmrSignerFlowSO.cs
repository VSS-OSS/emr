using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrSignerFlowSO : StagingObjectBase
    {
        public EmrSignerFlowSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_SIGNER_FLOW, bool>>> listEmrSignerFlowExpression = new List<System.Linq.Expressions.Expression<Func<EMR_SIGNER_FLOW, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_EMR_SIGNER_FLOW, bool>>> listVEmrSignerFlowExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_SIGNER_FLOW, bool>>>();
    }
}
