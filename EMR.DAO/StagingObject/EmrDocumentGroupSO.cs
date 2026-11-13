using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrDocumentGroupSO : StagingObjectBase
    {
        public EmrDocumentGroupSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT_GROUP, bool>>> listEmrDocumentGroupExpression = new List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT_GROUP, bool>>>();
    }
}
