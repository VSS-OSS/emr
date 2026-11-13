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
    class EmrViewerGetViewBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrViewerGetViewBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrViewerGetViewBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<V_EMR_VIEWER> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrViewerViewFilterQuery filterQuery = new EmrViewerViewFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrViewerDAO.GetView(filterQuery.Query(), param);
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
