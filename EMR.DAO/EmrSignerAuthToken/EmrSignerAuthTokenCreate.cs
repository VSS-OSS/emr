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
    partial class EmrSignerAuthTokenCreate : EntityBase
    {
        public EmrSignerAuthTokenCreate()
           : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGNER_AUTH_TOKEN>();
        }

        private BridgeDAO<EMR_SIGNER_AUTH_TOKEN> bridgeDAO;

        public bool Create(EMR_SIGNER_AUTH_TOKEN data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_SIGNER_AUTH_TOKEN> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
