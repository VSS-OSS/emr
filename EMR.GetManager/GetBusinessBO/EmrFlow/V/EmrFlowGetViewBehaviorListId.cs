using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetBusinessBO.EmrFlow.V
{
    class EmrFlowGetViewBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrFlowGetViewBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrFlowGetViewBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<V_EMR_FLOW> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrFlowViewFilterQuery filterQuery = new EmrFlowViewFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrFlowDAO.GetView(filterQuery.Query(), param);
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
