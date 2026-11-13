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
    class EmrRecordTypeGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrRecordTypeFilterQuery filterQuery;

        internal EmrRecordTypeGetBehaviorFilterQuery(EmrRecordTypeFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrRecordTypeGetBehaviorFilterQuery(CommonParam param, EmrRecordTypeFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_RECORD_TYPE> result = null;
            try
            {
                result = DAOWorker.EmrRecordTypeDAO.Get(this.filterQuery.Query(), param);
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
