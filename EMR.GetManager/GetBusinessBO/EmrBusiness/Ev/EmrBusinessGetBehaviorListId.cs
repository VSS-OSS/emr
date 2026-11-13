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
    class EmrBusinessGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrBusinessGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrBusinessGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_BUSINESS> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrBusinessFilterQuery filterQuery = new EmrBusinessFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrBusinessDAO.Get(filterQuery.Query(), param);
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
