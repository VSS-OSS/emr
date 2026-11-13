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
    class EmrDeviceGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrDeviceGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrDeviceGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_DEVICE> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrDeviceFilterQuery filterQuery = new EmrDeviceFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrDeviceDAO.Get(filterQuery.Query(), param);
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
