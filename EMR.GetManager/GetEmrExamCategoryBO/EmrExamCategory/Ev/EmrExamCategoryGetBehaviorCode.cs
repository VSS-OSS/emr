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
    class EmrExamCategoryGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrExamCategoryGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrExamCategoryGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_EXAM_CATEGORY result = null;
            try
            {
                result = DAOWorker.EmrExamCategoryDAO.GetByCode(this.filter, new EmrExamCategoryFilterQuery().Query());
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
