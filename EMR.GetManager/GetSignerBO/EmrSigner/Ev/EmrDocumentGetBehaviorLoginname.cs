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
    class EmrSignerGetBehaviorLoginname : BusinessBase, IGet
    {
        private string filter;

        internal EmrSignerGetBehaviorLoginname(string loginname)
            : base()
        {
            this.filter = loginname;
        }

        internal EmrSignerGetBehaviorLoginname(CommonParam param, string loginname)
            : base(param)
        {
            this.filter = loginname;
        }

        object IGet.Get()
        {
            EMR_SIGNER result = null;
            try
            {
                result = DAOWorker.EmrSignerDAO.GetByLoginname(this.filter, new EmrSignerFilterQuery().Query());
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
