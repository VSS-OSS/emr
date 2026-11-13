using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrSign.Ev
{
    class EmrSignGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrSignFilterQuery filterQuery;

        internal EmrSignGetBehaviorFilterQuery(EmrSignFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrSignGetBehaviorFilterQuery(CommonParam param, EmrSignFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_SIGN> result = null;
            try
            {
                result = DAOWorker.EmrSignDAO.Get(this.filterQuery.Query(), param);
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
