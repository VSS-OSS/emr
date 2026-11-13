using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.SqlBO;

namespace EMR.GetManager.GetDocumentBO.EmrSign.V
{
    class EmrSignGetViewBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrSignViewFilterQuery filterQuery;

        internal EmrSignGetViewBehaviorFilterQuery(EmrSignViewFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrSignGetViewBehaviorFilterQuery(CommonParam param, EmrSignViewFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<V_EMR_SIGN> result = null;
            try
            {
                result = DAOWorker.EmrSignDAO.GetView(this.filterQuery.Query(), param);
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
