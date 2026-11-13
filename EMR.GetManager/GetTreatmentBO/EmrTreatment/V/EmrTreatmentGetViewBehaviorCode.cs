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
    class EmrTreatmentGetViewBehaviorCode: BusinessBase, IGet
    {
        private string filter;

        internal EmrTreatmentGetViewBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrTreatmentGetViewBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            V_EMR_TREATMENT result = null;
            try
            {
                result = DAOWorker.EmrTreatmentDAO.GetViewByCode(this.filter, new EmrTreatmentViewFilterQuery().Query());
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
