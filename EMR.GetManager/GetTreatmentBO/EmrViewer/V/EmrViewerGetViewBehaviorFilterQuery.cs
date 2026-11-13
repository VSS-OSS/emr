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
    class EmrViewerGetViewBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrViewerViewFilterQuery filterQuery;

        internal EmrViewerGetViewBehaviorFilterQuery(EmrViewerViewFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrViewerGetViewBehaviorFilterQuery(CommonParam param, EmrViewerViewFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<V_EMR_VIEWER> result = null;
            try
            {
                result = DAOWorker.EmrViewerDAO.GetView(this.filterQuery.Query(), param);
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
