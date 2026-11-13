using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetSignerBO.EmrSigner.Ev
{
    class EmrSignerGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrSignerGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrSignerGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_SIGNER> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrSignerFilterQuery filterQuery = new EmrSignerFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrSignerDAO.Get(filterQuery.Query(), param);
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
