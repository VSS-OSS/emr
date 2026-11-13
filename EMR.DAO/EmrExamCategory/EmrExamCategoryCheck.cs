using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrExamCategory
{
    partial class EmrExamCategoryCheck : EntityBase
    {
        public EmrExamCategoryCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_EXAM_CATEGORY>();
        }

        private BridgeDAO<EMR_EXAM_CATEGORY> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
