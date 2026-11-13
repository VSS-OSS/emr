using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetEmrSignFlowUserBO.EmrSignFlowUser.V
{
    class EmrSignFlowUserGetViewBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrSignFlowUserGetViewBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrSignFlowUserGetViewBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<V_EMR_SIGN_FLOW_USER> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrSignFlowUserViewFilterQuery filterQuery = new EmrSignFlowUserViewFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrSignFlowUserDAO.GetView(filterQuery.Query(), param);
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
