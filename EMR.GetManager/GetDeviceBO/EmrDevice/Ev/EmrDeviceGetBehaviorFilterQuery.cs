using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDeviceBO.EmrDevice.Ev
{
    class EmrDeviceGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrDeviceFilterQuery filterQuery;

        internal EmrDeviceGetBehaviorFilterQuery(EmrDeviceFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrDeviceGetBehaviorFilterQuery(CommonParam param, EmrDeviceFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_DEVICE> result = null;
            try
            {
                result = DAOWorker.EmrDeviceDAO.Get(this.filterQuery.Query(), param);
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
