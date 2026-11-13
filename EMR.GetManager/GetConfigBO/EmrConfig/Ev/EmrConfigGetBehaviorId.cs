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
    class EmrConfigGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrConfigGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrConfigGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_CONFIG result = null;
            try
            {
                result = DAOWorker.EmrConfigDAO.GetById(this.filter, new EmrConfigFilterQuery().Query());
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
