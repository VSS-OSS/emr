using EMR.BusinessManager.EmrExamCategoryBO.EmrExamCategory.SaveAll;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;

namespace EMR.BusinessManager.EmrExamCategoryBO
{
    class SaveAll : BusinessBase
    {
        private object entity;

        internal SaveAll(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IExecute Execute<T>()
        {
            IExecute result = null;
            try
            {
                if (TypeCollection.EmrExamCategorySaveAll.Contains(typeof(T)))
                {
                    result = EmrExamCategorySaveAllFactory.MakeIExecute(param, this.entity);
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
