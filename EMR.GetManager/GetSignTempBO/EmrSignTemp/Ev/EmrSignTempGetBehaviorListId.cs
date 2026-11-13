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
    class EmrSignTempGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrSignTempGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrSignTempGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_SIGN_TEMP> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrSignTempFilterQuery filterQuery = new EmrSignTempFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrSignTempDAO.Get(filterQuery.Query(), param);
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
