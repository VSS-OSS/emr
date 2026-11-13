using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.DAO.StagingObject
{
    public class EmrSignerAuthTokenSO : StagingObjectBase
    {
        public EmrSignerAuthTokenSO(){}
        public List<System.Linq.Expressions.Expression<Func<EMR_SIGNER_AUTH_TOKEN, bool>>> listEmrSignerAuthTokenExpression = new List<System.Linq.Expressions.Expression<Func<EMR_SIGNER_AUTH_TOKEN, bool>>>();
    }
}
