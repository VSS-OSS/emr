using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace EMR.DAO.EmrSignTemp
{
    partial class EmrSignTempCheck : EntityBase
    {
        public EmrSignTempCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN_TEMP>();
        }

        private BridgeDAO<EMR_SIGN_TEMP> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
