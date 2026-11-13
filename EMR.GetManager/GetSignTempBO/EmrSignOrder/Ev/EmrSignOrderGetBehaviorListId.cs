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
    class EmrSignOrderGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrSignOrderGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrSignOrderGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_SIGN_ORDER> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrSignOrderFilterQuery filterQuery = new EmrSignOrderFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrSignOrderDAO.Get(filterQuery.Query(), param);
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
