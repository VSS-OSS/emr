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
    class EmrExamCategoryGetViewBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrExamCategoryGetViewBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrExamCategoryGetViewBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            V_EMR_EXAM_CATEGORY result = null;
            try
            {
                result = DAOWorker.EmrExamCategoryDAO.GetViewByCode(this.filter, new EmrExamCategoryViewFilterQuery().Query());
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
