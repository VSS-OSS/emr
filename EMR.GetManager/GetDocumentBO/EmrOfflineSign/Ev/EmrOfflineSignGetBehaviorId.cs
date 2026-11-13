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
    class EmrOfflineSignGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrOfflineSignGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrOfflineSignGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_OFFLINE_SIGN result = null;
            try
            {
                result = DAOWorker.EmrOfflineSignDAO.GetById(this.filter, new EmrOfflineSignFilterQuery().Query());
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
