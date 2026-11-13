using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrDocumentSO : StagingObjectBase
    {
        public EmrDocumentSO()
        {

        }

        public List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT, bool>>> listEmrDocumentExpression = new List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT, bool>>> listVEmrDocumentExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_DOCUMENT, bool>>>();
    }
}
