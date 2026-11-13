using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetSignTempBO.EmrSignOrder.Ev
{
    class EmrSignOrderGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrSignOrderGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrSignOrderGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_SIGN_ORDER result = null;
            try
            {
                result = DAOWorker.EmrSignOrderDAO.GetById(this.filter, new EmrSignOrderFilterQuery().Query());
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
