using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrDocumentScanedSO : StagingObjectBase
    {
        public EmrDocumentScanedSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT_SCANED, bool>>> listEmrDocumentScanedExpression = new List<System.Linq.Expressions.Expression<Func<EMR_DOCUMENT_SCANED, bool>>>();
    }
}
