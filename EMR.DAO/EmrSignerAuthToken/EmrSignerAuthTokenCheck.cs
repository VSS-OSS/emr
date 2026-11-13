using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.DAO.EmrSignerAuthToken
{
    partial class EmrSignerAuthTokenCheck : EntityBase
    {
        public EmrSignerAuthTokenCheck()
           : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGNER_AUTH_TOKEN>();
        }

        private BridgeDAO<EMR_SIGNER_AUTH_TOKEN> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
