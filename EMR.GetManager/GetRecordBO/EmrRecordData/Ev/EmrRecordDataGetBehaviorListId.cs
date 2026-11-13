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
    class EmrRecordDataGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrRecordDataGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrRecordDataGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_RECORD_DATA> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrRecordDataFilterQuery filterQuery = new EmrRecordDataFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrRecordDataDAO.Get(filterQuery.Query(), param);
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
