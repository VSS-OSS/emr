using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrSignerSO : StagingObjectBase
    {
        public EmrSignerSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_SIGNER, bool>>> listEmrSignerExpression = new List<System.Linq.Expressions.Expression<Func<EMR_SIGNER, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_EMR_SIGNER, bool>>> listVEmrSignerExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_SIGNER, bool>>>();
    }
}
