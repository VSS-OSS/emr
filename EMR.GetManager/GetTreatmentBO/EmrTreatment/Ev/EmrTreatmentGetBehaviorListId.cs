using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetTreatmentBO.EmrTreatment.Ev
{
    class EmrTreatmentGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrTreatmentGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrTreatmentGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_TREATMENT> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrTreatmentFilterQuery filterQuery = new EmrTreatmentFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrTreatmentDAO.Get(filterQuery.Query(), param);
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
