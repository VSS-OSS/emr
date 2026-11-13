using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetTreatmentBO.EmrViewer.V
{
    class EmrViewerGetViewBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrViewerGetViewBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrViewerGetViewBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            V_EMR_VIEWER result = null;
            try
            {
                result = DAOWorker.EmrViewerDAO.GetViewById(this.filter, new EmrViewerViewFilterQuery().Query());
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
