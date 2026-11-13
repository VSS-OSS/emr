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
    class EmrExamCategoryGetViewBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrExamCategoryGetViewBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrExamCategoryGetViewBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<V_EMR_EXAM_CATEGORY> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrExamCategoryViewFilterQuery filterQuery = new EmrExamCategoryViewFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrExamCategoryDAO.GetView(filterQuery.Query(), param);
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
