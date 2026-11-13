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
    class EmrTreatmentGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrTreatmentGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrTreatmentGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_TREATMENT result = null;
            try
            {
                result = DAOWorker.EmrTreatmentDAO.GetByCode(this.filter, new EmrTreatmentFilterQuery().Query());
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
