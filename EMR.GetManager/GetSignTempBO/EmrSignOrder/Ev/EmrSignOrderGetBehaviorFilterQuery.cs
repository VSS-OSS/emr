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
    class EmrSignOrderGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrSignOrderFilterQuery filterQuery;

        internal EmrSignOrderGetBehaviorFilterQuery(EmrSignOrderFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrSignOrderGetBehaviorFilterQuery(CommonParam param, EmrSignOrderFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_SIGN_ORDER> result = null;
            try
            {
                result = DAOWorker.EmrSignOrderDAO.Get(this.filterQuery.Query(), param);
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
