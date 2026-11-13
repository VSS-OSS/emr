using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrOfflineSign.Ev
{
    class EmrOfflineSignGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrOfflineSignGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrOfflineSignGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_OFFLINE_SIGN> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrOfflineSignFilterQuery filterQuery = new EmrOfflineSignFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrOfflineSignDAO.Get(filterQuery.Query(), param);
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
