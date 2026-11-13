using EMR.GetManager.GetEmrExamCategoryBO.EmrExamCategory.Ev;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetEmrExamCategoryBO
{
    class Get : BusinessBase
    {
        private object entity;

        internal Get(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IGet Execute<T>()
        {
            IGet result = null;
            try
            {
                if (TypeCollection.EmrExamCategory.Contains(typeof(T)))
                {
                    result = EmrExamCategoryGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else
                {
                    LogSystem.Warn("Type Do not in TypeCollection - GetEmrExamCategoryBO." + (this.ClassName ?? "") + LogUtil.TraceData(". Type", typeof(T)));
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
