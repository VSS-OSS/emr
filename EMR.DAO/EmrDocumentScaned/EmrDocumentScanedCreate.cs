using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrDocumentScaned
{
    partial class EmrDocumentScanedCreate : EntityBase
    {
        public EmrDocumentScanedCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_DOCUMENT_SCANED>();
        }

        private BridgeDAO<EMR_DOCUMENT_SCANED> bridgeDAO;

        public bool Create(EMR_DOCUMENT_SCANED data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_DOCUMENT_SCANED> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
