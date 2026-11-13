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
    class EmrRecordGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrRecordGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrRecordGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_RECORD> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrRecordFilterQuery filterQuery = new EmrRecordFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrRecordDAO.Get(filterQuery.Query(), param);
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
