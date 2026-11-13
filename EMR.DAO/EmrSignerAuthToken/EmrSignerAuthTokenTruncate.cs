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
    partial class EmrSignerAuthTokenTruncate : EntityBase
    {
        public EmrSignerAuthTokenTruncate()
           : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGNER_AUTH_TOKEN>();
        }

        private BridgeDAO<EMR_SIGNER_AUTH_TOKEN> bridgeDAO;

        public bool Truncate(EMR_SIGNER_AUTH_TOKEN data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }
        public bool TruncateList(List<EMR_SIGNER_AUTH_TOKEN> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
