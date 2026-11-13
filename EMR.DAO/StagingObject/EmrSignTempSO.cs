using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrSignTempSO : StagingObjectBase
    {
        public EmrSignTempSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_SIGN_TEMP, bool>>> listEmrSignTempExpression = new List<System.Linq.Expressions.Expression<Func<EMR_SIGN_TEMP, bool>>>();
    }
}
