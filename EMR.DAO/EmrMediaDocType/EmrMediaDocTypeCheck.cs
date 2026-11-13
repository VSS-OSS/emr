using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrMediaDocType
{
    partial class EmrMediaDocTypeCheck : EntityBase
    {
        public EmrMediaDocTypeCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_MEDIA_DOC_TYPE>();
        }

        private BridgeDAO<EMR_MEDIA_DOC_TYPE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
