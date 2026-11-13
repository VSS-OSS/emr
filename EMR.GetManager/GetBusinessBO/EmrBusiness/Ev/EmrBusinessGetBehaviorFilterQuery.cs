using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetBusinessBO.EmrBusiness.Ev
{
    class EmrBusinessGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrBusinessFilterQuery filterQuery;

        internal EmrBusinessGetBehaviorFilterQuery(EmrBusinessFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrBusinessGetBehaviorFilterQuery(CommonParam param, EmrBusinessFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_BUSINESS> result = null;
            try
            {
                result = DAOWorker.EmrBusinessDAO.Get(this.filterQuery.Query(), param);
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
