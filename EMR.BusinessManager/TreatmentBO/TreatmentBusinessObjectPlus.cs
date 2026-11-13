using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.TreatmentBO
{
    partial class TreatmentBusinessObject : BusinessBase
    {
        internal bool CreateOrUpdate<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new CreateOrUpdate(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref  resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal IExecute ApproveBehavior<T>(object data)
        {
            IExecute result = null;
            try
            {
                result = new Approve(param, data).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        internal bool Approve<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Approve(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal IExecute RejectBehavior<T>(object data)
        {
            IExecute result = null;
            try
            {
                result = new Reject(param, data).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        internal bool Reject<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Reject(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref resultData) : false;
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
