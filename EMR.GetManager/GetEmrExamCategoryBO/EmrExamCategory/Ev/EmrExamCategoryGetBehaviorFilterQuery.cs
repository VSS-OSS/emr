using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetEmrExamCategoryBO.EmrExamCategory.Ev
{
    class EmrExamCategoryGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrExamCategoryFilterQuery filterQuery;

        internal EmrExamCategoryGetBehaviorFilterQuery(EmrExamCategoryFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrExamCategoryGetBehaviorFilterQuery(CommonParam param, EmrExamCategoryFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_EXAM_CATEGORY> result = null;
            try
            {
                result = DAOWorker.EmrExamCategoryDAO.Get(this.filterQuery.Query(), param);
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
