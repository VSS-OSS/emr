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
    class EmrConfigGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrConfigGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrConfigGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_CONFIG> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrConfigFilterQuery filterQuery = new EmrConfigFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrConfigDAO.Get(filterQuery.Query(), param);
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
