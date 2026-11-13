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
        internal TreatmentBusinessObject()
            : base()
        {

        }

        internal TreatmentBusinessObject(CommonParam param)
            : base(param)
        {

        }

        internal IExecute CreateBehavior<T>(object data)
        {
            IExecute result = null;
            try
            {
                result = new Create(param, data).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        internal bool Create<T>(object data)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Create(param, data).Execute<T>();
                result = behavior != null ? behavior.Run() : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal bool Create<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Create(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref  resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal IExecute UpdateBehavior<T>(object data, object beforeData)
        {
            IExecute result = null;
            try
            {
                result = new Update(param, data, beforeData).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        internal bool Update<T>(object data, object beforeData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Update(param, data, beforeData).Execute<T>();
                result = behavior != null ? behavior.Run() : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal IExecute TruncateBehavior<T>(object data, object beforeData)
        {
            IExecute result = null;
            try
            {
                result = new Truncate(param, data, beforeData).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        internal bool Truncate<T>(object data, object beforeData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Truncate(param, data, beforeData).Execute<T>();
                result = behavior != null ? behavior.Run() : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal IExecute LockBehavior<T>(object data)
        {
            IExecute result = null;
            try
            {
                result = new Lock(param, data).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        internal bool Lock<T>(object data)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Lock(param, data).Execute<T>();
                result = behavior != null ? behavior.Run() : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal IExecute UnlockBehavior<T>(object data)
        {
            IExecute result = null;
            try
            {
                result = new Unlock(param, data).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        internal bool Unlock<T>(object data)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Unlock(param, data).Execute<T>();
                result = behavior != null ? behavior.Run() : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal bool CheckViewer<T>(object data)
        {
            bool result = false;
            try
            {
                IExecute behavior = new CheckViewer(param, data).Execute<T>();
                result = behavior != null ? behavior.Run() : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal IExecute ApproveSignBehavior<T>(object data)
        {
            IExecute result = null;
            try
            {
                result = new ApproveSign(param, data).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        internal bool ApproveSign<T>(object data)
        {
            bool result = false;
            try
            {
                IExecute behavior = new ApproveSign(param, data).Execute<T>();
                result = behavior != null ? behavior.Run() : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal IExecute UnapproveSignBehavior<T>(object data)
        {
            IExecute result = null;
            try
            {
                result = new UnapproveSign(param, data).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        internal bool UnapproveSign<T>(object data)
        {
            bool result = false;
            try
            {
                IExecute behavior = new UnapproveSign(param, data).Execute<T>();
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
