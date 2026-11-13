using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrViewer
{
    partial class EmrViewerCreate : EntityBase
    {
        public EmrViewerCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_VIEWER>();
        }

        private BridgeDAO<EMR_VIEWER> bridgeDAO;

        public bool Create(EMR_VIEWER data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_VIEWER> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
