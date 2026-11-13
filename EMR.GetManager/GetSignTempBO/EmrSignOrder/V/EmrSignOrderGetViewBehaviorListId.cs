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
    class EmrSignOrderGetViewBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrSignOrderGetViewBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrSignOrderGetViewBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<V_EMR_SIGN_ORDER> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrSignOrderViewFilterQuery filterQuery = new EmrSignOrderViewFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrSignOrderDAO.GetView(filterQuery.Query(), param);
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
