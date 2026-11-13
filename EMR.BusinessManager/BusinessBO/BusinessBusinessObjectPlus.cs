using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.BusinessBO
{
    partial class BusinessBusinessObject : BusinessBase
    {
        internal IExecute DeleteBehavior<T>(object data)
        {
            IExecute result = null;
            try
            {
                result = new Delete(param, data).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        internal bool Delete<T>(object data)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Delete(param, data).Execute<T>();
                result = behavior != null ? behavior.Run() : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }
    }
}
