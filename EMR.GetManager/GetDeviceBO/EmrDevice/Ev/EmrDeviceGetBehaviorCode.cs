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
    class EmrDeviceGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrDeviceGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrDeviceGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_DEVICE result = null;
            try
            {
                result = DAOWorker.EmrDeviceDAO.GetByCode(this.filter, new EmrDeviceFilterQuery().Query());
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
