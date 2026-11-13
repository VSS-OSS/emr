using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetBusinessBO.EmrFlow.Ev
{
    class EmrFlowGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrFlowGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrFlowGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_FLOW> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrFlowFilterQuery filterQuery = new EmrFlowFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrFlowDAO.Get(filterQuery.Query(), param);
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
