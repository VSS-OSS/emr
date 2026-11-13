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
    class EmrExamCategoryGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrExamCategoryGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrExamCategoryGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_EXAM_CATEGORY> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrExamCategoryFilterQuery filterQuery = new EmrExamCategoryFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrExamCategoryDAO.Get(filterQuery.Query(), param);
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
