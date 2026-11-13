using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrDocumentContentSO : StagingObjectBase
    {
        public EmrDocumentContentSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT_CONTENT, bool>>> listEmrDocumentContentExpression = new List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT_CONTENT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT_CONTENT, bool>>> listVEmrDocumentContentExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT_CONTENT, bool>>>();
    }
}
