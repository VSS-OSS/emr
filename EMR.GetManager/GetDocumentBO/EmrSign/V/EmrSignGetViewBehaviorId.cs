using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrSign.V
{
    class EmrSignGetViewBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrSignGetViewBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrSignGetViewBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            V_EMR_SIGN result = null;
            try
            {
                result = DAOWorker.EmrSignDAO.GetViewById(this.filter, new EmrSignViewFilterQuery().Query());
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
