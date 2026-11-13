using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetBusinessBO.EmrBusiness.Ev
{
    class EmrBusinessGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrBusinessGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrBusinessGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_BUSINESS result = null;
            try
            {
                result = DAOWorker.EmrBusinessDAO.GetByCode(this.filter, new EmrBusinessFilterQuery().Query());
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
