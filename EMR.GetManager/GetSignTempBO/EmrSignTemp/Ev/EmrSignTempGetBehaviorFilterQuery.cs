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
    class EmrSignTempGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrSignTempFilterQuery filterQuery;

        internal EmrSignTempGetBehaviorFilterQuery(EmrSignTempFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrSignTempGetBehaviorFilterQuery(CommonParam param, EmrSignTempFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_SIGN_TEMP> result = null;
            try
            {
                result = DAOWorker.EmrSignTempDAO.Get(this.filterQuery.Query(), param);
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
