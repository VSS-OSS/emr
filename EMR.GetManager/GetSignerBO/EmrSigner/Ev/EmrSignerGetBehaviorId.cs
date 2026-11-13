using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetSignerBO.EmrSigner.Ev
{
    class EmrSignerGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrSignerGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrSignerGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_SIGNER result = null;
            try
            {
                result = DAOWorker.EmrSignerDAO.GetById(this.filter, new EmrSignerFilterQuery().Query());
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
