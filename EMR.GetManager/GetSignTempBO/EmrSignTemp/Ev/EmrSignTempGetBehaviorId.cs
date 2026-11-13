using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetSignTempBO.EmrSignTemp.Ev
{
    class EmrSignTempGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrSignTempGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrSignTempGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_SIGN_TEMP result = null;
            try
            {
                result = DAOWorker.EmrSignTempDAO.GetById(this.filter, new EmrSignTempFilterQuery().Query());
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
