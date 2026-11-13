using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetTreatmentBO.EmrTreatment.V
{
    class EmrTreatmentGetViewBehaviorListId: BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrTreatmentGetViewBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrTreatmentGetViewBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<V_EMR_TREATMENT> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrTreatmentViewFilterQuery filterQuery = new EmrTreatmentViewFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrTreatmentDAO.GetView(filterQuery.Query(), param);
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
