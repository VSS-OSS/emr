using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrMediaDocTypeSO : StagingObjectBase
    {
        public EmrMediaDocTypeSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_MEDIA_DOC_TYPE, bool>>> listEmrMediaDocTypeExpression = new List<System.Linq.Expressions.Expression<Func<EMR_MEDIA_DOC_TYPE, bool>>>();
    }
}
