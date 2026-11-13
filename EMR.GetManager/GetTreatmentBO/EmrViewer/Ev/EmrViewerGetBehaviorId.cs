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
    class EmrViewerGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrViewerGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrViewerGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_VIEWER result = null;
            try
            {
                result = DAOWorker.EmrViewerDAO.GetById(this.filter, new EmrViewerFilterQuery().Query());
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
