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
    class EmrSignerAuthTokenGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrSignerAuthTokenFilterQuery filterQuery;

        internal EmrSignerAuthTokenGetBehaviorFilterQuery(EmrSignerAuthTokenFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrSignerAuthTokenGetBehaviorFilterQuery(CommonParam param, EmrSignerAuthTokenFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_SIGNER_AUTH_TOKEN> result = null;
            try
            {
                result = DAOWorker.EmrSignerAuthTokenDAO.Get(this.filterQuery.Query(), param);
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
