using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetEmrExamCategoryBO.EmrExamCategory.V
{
    class EmrExamCategoryGetViewBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrExamCategoryViewFilterQuery filterQuery;

        internal EmrExamCategoryGetViewBehaviorFilterQuery(EmrExamCategoryViewFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrExamCategoryGetViewBehaviorFilterQuery(CommonParam param, EmrExamCategoryViewFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<V_EMR_EXAM_CATEGORY> result = null;
            try
            {
                result = DAOWorker.EmrExamCategoryDAO.GetView(this.filterQuery.Query(), param);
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
