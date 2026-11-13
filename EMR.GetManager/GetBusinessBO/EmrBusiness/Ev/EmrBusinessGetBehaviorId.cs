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
    class EmrBusinessGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrBusinessGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrBusinessGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_BUSINESS result = null;
            try
            {
                result = DAOWorker.EmrBusinessDAO.GetById(this.filter, new EmrBusinessFilterQuery().Query());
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
