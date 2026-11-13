using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetRecordBO.EmrRecordData.Ev
{
    class EmrRecordDataGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrRecordDataGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrRecordDataGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_RECORD_DATA result = null;
            try
            {
                result = DAOWorker.EmrRecordDataDAO.GetById(this.filter, new EmrRecordDataFilterQuery().Query());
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
