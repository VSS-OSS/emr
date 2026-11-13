using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetBusinessBO.EmrSignerFlow.V
{
    class EmrSignerFlowGetViewBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrSignerFlowGetViewBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrSignerFlowGetViewBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<V_EMR_SIGNER_FLOW> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrSignerFlowViewFilterQuery filterQuery = new EmrSignerFlowViewFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrSignerFlowDAO.GetView(filterQuery.Query(), param);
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
