using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrSigner
{
    partial class EmrSignerCheck : EntityBase
    {
        public EmrSignerCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGNER>();
        }

        private BridgeDAO<EMR_SIGNER> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
