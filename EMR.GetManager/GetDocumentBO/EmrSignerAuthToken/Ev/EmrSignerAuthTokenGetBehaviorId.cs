using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetDocumentBO.EmrSignerAuthToken.Ev
{
    class EmrSignerAuthTokenGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrSignerAuthTokenGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrSignerAuthTokenGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_SIGNER_AUTH_TOKEN result = null;
            try
            {
                result = DAOWorker.EmrSignerAuthTokenDAO.GetById(this.filter, new EmrSignerAuthTokenFilterQuery().Query());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
