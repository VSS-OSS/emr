using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrExamCategory
{
    partial class EmrExamCategoryCreate : EntityBase
    {
        public EmrExamCategoryCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_EXAM_CATEGORY>();
        }

        private BridgeDAO<EMR_EXAM_CATEGORY> bridgeDAO;

        public bool Create(EMR_EXAM_CATEGORY data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_EXAM_CATEGORY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
