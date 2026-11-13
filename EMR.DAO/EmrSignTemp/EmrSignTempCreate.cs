using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrSignTemp
{
    partial class EmrSignTempCreate : EntityBase
    {
        public EmrSignTempCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_SIGN_TEMP>();
        }

        private BridgeDAO<EMR_SIGN_TEMP> bridgeDAO;

        public bool Create(EMR_SIGN_TEMP data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_SIGN_TEMP> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
