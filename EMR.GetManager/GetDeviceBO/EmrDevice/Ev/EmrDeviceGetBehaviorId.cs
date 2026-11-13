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
    class EmrDeviceGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrDeviceGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrDeviceGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_DEVICE result = null;
            try
            {
                result = DAOWorker.EmrDeviceDAO.GetById(this.filter, new EmrDeviceFilterQuery().Query());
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
