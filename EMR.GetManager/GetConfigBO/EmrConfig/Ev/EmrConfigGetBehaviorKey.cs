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
    class EmrConfigGetBehaviorKey : BusinessBase, IGet
    {
        private string filter;

        internal EmrConfigGetBehaviorKey(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrConfigGetBehaviorKey(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_CONFIG result = null;
            try
            {
                result = DAOWorker.EmrConfigDAO.GetByKey(this.filter, new EmrConfigFilterQuery().Query());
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
