using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrSigner
{
    partial class EmrSignerCreate : EntityBase
    {
        public EmrSignerCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGNER>();
        }

        private BridgeDAO<EMR_SIGNER> bridgeDAO;

        public bool Create(EMR_SIGNER data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_SIGNER> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
