using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace EMR.DAO.EmrTreatment
{
    partial class EmrTreatmentCreate : EntityBase
    {
        public EmrTreatmentCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<EMR_TREATMENT>();
        }

        private BridgeDAO<EMR_TREATMENT> bridgeDAO;

        public bool Create(EMR_TREATMENT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<EMR_TREATMENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
