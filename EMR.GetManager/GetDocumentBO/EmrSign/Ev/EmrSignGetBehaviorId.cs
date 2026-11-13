using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrSign.Ev
{
    class EmrSignGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrSignGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrSignGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_SIGN result = null;
            try
            {
                result = DAOWorker.EmrSignDAO.GetById(this.filter, new EmrSignFilterQuery().Query());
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
