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
    class EmrRecordGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrRecordGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrRecordGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_RECORD result = null;
            try
            {
                result = DAOWorker.EmrRecordDAO.GetById(this.filter, new EmrRecordFilterQuery().Query());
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
