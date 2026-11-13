using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetSignTempBO.EmrSignOrder.V
{
    class EmrSignOrderGetViewBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrSignOrderViewFilterQuery filterQuery;

        internal EmrSignOrderGetViewBehaviorFilterQuery(EmrSignOrderViewFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrSignOrderGetViewBehaviorFilterQuery(CommonParam param, EmrSignOrderViewFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<V_EMR_SIGN_ORDER> result = null;
            try
            {
                result = DAOWorker.EmrSignOrderDAO.GetView(this.filterQuery.Query(), param);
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
