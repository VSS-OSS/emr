using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.GetManager.GetDocumentBO.EmrDocument.Ev;

namespace EMR.CheckBusiness.EmrDocumentContent
{
    public class EmrDocumentContentCheckVerifyConstraint
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool valid = true;
            try
            {
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        public static bool Verify(CommonParam param, List<long> ids)
        {
            bool valid = true;
            try
            {
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
