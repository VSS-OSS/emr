using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrExamCategory
{
    partial class EmrExamCategoryTruncate : EntityBase
    {
        public EmrExamCategoryTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_EXAM_CATEGORY>();
        }

        private BridgeDAO<EMR_EXAM_CATEGORY> bridgeDAO;

        public bool Truncate(EMR_EXAM_CATEGORY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<EMR_EXAM_CATEGORY> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
