using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrExamCategorySO : StagingObjectBase
    {
        public EmrExamCategorySO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_EXAM_CATEGORY, bool>>> listEmrExamCategoryExpression = new List<System.Linq.Expressions.Expression<Func<EMR_EXAM_CATEGORY, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_EMR_EXAM_CATEGORY, bool>>> listVEmrExamCategoryExpression = new List<System.Linq.Expressions.Expression<Func<V_EMR_EXAM_CATEGORY, bool>>>();
    }
}
