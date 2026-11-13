using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrSign.V
{
    class EmrSignGetViewBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrSignGetViewBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrSignGetViewBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<V_EMR_SIGN> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrSignViewFilterQuery filterQuery = new EmrSignViewFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrSignDAO.GetView(filterQuery.Query(), param);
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
