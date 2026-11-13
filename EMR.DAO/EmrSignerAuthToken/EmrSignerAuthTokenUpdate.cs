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
    partial class EmrSignerAuthTokenUpdate : EntityBase
    {
        public EmrSignerAuthTokenUpdate()
           : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGNER_AUTH_TOKEN>();
        }

        private BridgeDAO<EMR_SIGNER_AUTH_TOKEN> bridgeDAO;

        public bool Update(EMR_SIGNER_AUTH_TOKEN data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }
        public bool UpdateList(List<EMR_SIGNER_AUTH_TOKEN> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
