using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetRecordBO.EmrRecord.Ev
{
    class EmrRecordGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrRecordGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrRecordGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_RECORD result = null;
            try
            {
                result = DAOWorker.EmrRecordDAO.GetByCode(this.filter, new EmrRecordFilterQuery().Query());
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
