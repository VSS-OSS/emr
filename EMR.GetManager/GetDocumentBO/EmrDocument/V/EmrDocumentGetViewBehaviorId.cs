using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrDocument.V
{
    class EmrDocumentGetViewBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrDocumentGetViewBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrDocumentGetViewBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            V_EMR_DOCUMENT result = null;
            try
            {
                result = DAOWorker.EmrDocumentDAO.GetViewById(this.filter, new EmrDocumentViewFilterQuery().Query());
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
