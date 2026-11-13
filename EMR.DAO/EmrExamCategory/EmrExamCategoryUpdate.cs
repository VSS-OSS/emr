using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrExamCategory
{
    partial class EmrExamCategoryUpdate : EntityBase
    {
        public EmrExamCategoryUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_EXAM_CATEGORY>();
        }

        private BridgeDAO<EMR_EXAM_CATEGORY> bridgeDAO;

        public bool Update(EMR_EXAM_CATEGORY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<EMR_EXAM_CATEGORY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
