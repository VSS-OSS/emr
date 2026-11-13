using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetTreatmentBO
{
    public class GetTreatmentBusiness : BusinessBase
    {
        public GetTreatmentBusiness()
            : base()
        {
            
        }

        public GetTreatmentBusiness(CommonParam param)
            : base(param)
        {
            
        }

        public IGet GetBehavior<T>(object data)
        {
            IGet result = null;
            try
            {
                result = new Get(param, data).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        public T Get<T>(object data)
        {
            T result = default(T);
            try
            {
                IGet behavior = new Get(param, data).Execute<T>();
                result = behavior != null ? (T)System.Convert.ChangeType(behavior.Get(), typeof(T)) : default(T);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = default(T);
            }
            return result;
        }

        public IGet GetViewBehavior<T>(object data)
        {
            IGet result = null;
            try
            {
                result = new GetView(param, data).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        public T GetView<T>(object data)
        {
            T result = default(T);
            try
            {
                IGet behavior = new GetView(param, data).Execute<T>();
                result = behavior != null ? (T)System.Convert.ChangeType(behavior.Get(), typeof(T)) : default(T);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = default(T);
            }
            return result;
        }
    }
}
