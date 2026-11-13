using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetTreatmentBO.EmrViewer.Ev
{
    class EmrViewerGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrViewerFilterQuery filterQuery;

        internal EmrViewerGetBehaviorFilterQuery(EmrViewerFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrViewerGetBehaviorFilterQuery(CommonParam param, EmrViewerFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_VIEWER> result = null;
            try
            {
                result = DAOWorker.EmrViewerDAO.Get(this.filterQuery.Query(), param);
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
