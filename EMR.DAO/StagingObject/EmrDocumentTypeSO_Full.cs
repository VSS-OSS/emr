using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrDocumentTypeSO : StagingObjectBase
    {
        public EmrDocumentTypeSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT_TYPE, bool>>> listEmrDocumentTypeExpression = new List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT_TYPE, bool>>>();
        //public List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT_TYPE, bool>>> listVEmrDocumentTypeExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT_TYPE, bool>>>();
    }
}
