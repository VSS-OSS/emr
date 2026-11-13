using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace EMR.DAO.StagingObject
{
    public class EmrDeviceSO : StagingObjectBase
    {
        public EmrDeviceSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<EMR_DEVICE, bool>>> listEmrDeviceExpression = new List<System.Linq.Expressions.Expression<Func<EMR_DEVICE, bool>>>();
    }
}
