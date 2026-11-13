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
    class EmrRecordDataGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrRecordDataFilterQuery filterQuery;

        internal EmrRecordDataGetBehaviorFilterQuery(EmrRecordDataFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrRecordDataGetBehaviorFilterQuery(CommonParam param, EmrRecordDataFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_RECORD_DATA> result = null;
            try
            {
                result = DAOWorker.EmrRecordDataDAO.Get(this.filterQuery.Query(), param);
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
