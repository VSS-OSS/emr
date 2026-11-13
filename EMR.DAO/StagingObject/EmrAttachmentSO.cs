using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrAttachmentSO : StagingObjectBase
    {
        public EmrAttachmentSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_ATTACHMENT, bool>>> listEmrAttachmentExpression = new List<System.Linq.Expressions.Expression<Func<EMR_ATTACHMENT, bool>>>();
    }
}
