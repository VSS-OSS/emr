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
    class EmrSignerAuthTokenGetBehaviorListId : BusinessBase, IGet
    {
        private List<long> filter;

        internal EmrSignerAuthTokenGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrSignerAuthTokenGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_SIGNER_AUTH_TOKEN> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrSignerAuthTokenFilterQuery filterQuery = new EmrSignerAuthTokenFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrSignerAuthTokenDAO.Get(filterQuery.Query(), param);
                }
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
