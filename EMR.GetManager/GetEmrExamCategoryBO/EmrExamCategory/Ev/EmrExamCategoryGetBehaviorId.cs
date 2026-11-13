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
    class EmrExamCategoryGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrExamCategoryGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrExamCategoryGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_EXAM_CATEGORY result = null;
            try
            {
                result = DAOWorker.EmrExamCategoryDAO.GetById(this.filter, new EmrExamCategoryFilterQuery().Query());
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
