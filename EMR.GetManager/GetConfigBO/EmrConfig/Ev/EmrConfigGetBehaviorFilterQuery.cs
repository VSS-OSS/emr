using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetConfigBO.EmrConfig.Ev
{
    class EmrConfigGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrConfigFilterQuery filterQuery;

        internal EmrConfigGetBehaviorFilterQuery(EmrConfigFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrConfigGetBehaviorFilterQuery(CommonParam param, EmrConfigFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_CONFIG> result = null;
            try
            {
                result = DAOWorker.EmrConfigDAO.Get(this.filterQuery.Query(), param);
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
