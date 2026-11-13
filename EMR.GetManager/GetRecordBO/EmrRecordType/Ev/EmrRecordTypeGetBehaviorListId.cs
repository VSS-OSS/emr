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
    class EmrRecordTypeGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrRecordTypeGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrRecordTypeGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_RECORD_TYPE> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrRecordTypeFilterQuery filterQuery = new EmrRecordTypeFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrRecordTypeDAO.Get(filterQuery.Query(), param);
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
