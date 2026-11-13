using EMR.BusinessManager.Processor;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrSign
{
    class EmrSignUtil
    {
        internal static void SendMail(EMR_SIGN nextOld, EMR_SIGN nextNew)
        {
            try
            {
                if (nextNew != null && (nextOld == null || nextNew.LOGINNAME != nextOld.LOGINNAME))
                {
                    SendEmailToSignProcessor sendEmailProcessor = new SendEmailToSignProcessor();
                    sendEmailProcessor.Run(nextNew.DOCUMENT_ID);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        internal static List<EMR_SIGN> GetSignByDocumentId(long documentId)
        {
            List<EMR_SIGN> olds = null;
            EmrSignFilterQuery sFilter = new EmrSignFilterQuery();
            sFilter.ORDER_DIRECTION = "ASC";
            sFilter.ORDER_FIELD = "NUM_ORDER";
            sFilter.DOCUMENT_ID = documentId;
            olds = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(sFilter);
            return olds;
        }

    }
}
