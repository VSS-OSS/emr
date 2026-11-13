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
    class EmrSignTempGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrSignTempGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrSignTempGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_SIGN_TEMP result = null;
            try
            {
                result = DAOWorker.EmrSignTempDAO.GetByCode(this.filter, new EmrSignTempFilterQuery().Query());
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
