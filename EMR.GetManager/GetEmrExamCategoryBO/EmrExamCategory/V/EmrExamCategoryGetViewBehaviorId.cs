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
    class EmrExamCategoryGetViewBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrExamCategoryGetViewBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrExamCategoryGetViewBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            V_EMR_EXAM_CATEGORY result = null;
            try
            {
                result = DAOWorker.EmrExamCategoryDAO.GetViewById(this.filter, new EmrExamCategoryViewFilterQuery().Query());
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
