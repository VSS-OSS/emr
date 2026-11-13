using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetRecordBO.EmrRecordType.Ev
{
    class EmrRecordTypeGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrRecordTypeGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrRecordTypeGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_RECORD_TYPE result = null;
            try
            {
                result = DAOWorker.EmrRecordTypeDAO.GetById(this.filter, new EmrRecordTypeFilterQuery().Query());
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
