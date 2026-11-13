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
    class EmrViewerGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrViewerGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrViewerGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_VIEWER> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrViewerFilterQuery filterQuery = new EmrViewerFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrViewerDAO.Get(filterQuery.Query(), param);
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
