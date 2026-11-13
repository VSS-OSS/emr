using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.LibraryEventLog
{
    public partial class EventLog
    {
        private string GetLog(Enum enumBC)
        {
            string content = "";
            if (Language == LanguageEnum.Vietnamese)
            {
                switch (enumBC)
                {
                    case Enum.EmrTreatment_HuyKyDuyetHoSo: content = EventLogViResource.EmrTreatment_HuyKyDuyetHoSo; break;
                    case Enum.EmrTreatment_KyDuyetHoSo: content = EventLogViResource.EmrTreatment_KyDuyetHoSo; break;
                    case Enum.EmrDocumentEventLogDelete: content = EventLogViResource.EmrDocumentEventLogDelete; break;
                    case Enum.DocumentName: content = EventLogViResource.DocumentName; break;
                    case Enum.DocumentTypeName: content = EventLogViResource.DocumentTypeName; break;
                    case Enum.DocumentGroupName: content = EventLogViResource.DocumentGroupName; break;
                    case Enum.HisOrder: content = EventLogViResource.HisOrder; break;
                    case Enum.UnSigners: content = EventLogViResource.UnSigners; break;
                    case Enum.Signers: content = EventLogViResource.Signers; break;
                    case Enum.CancelLoginname: content = EventLogViResource.CancelLoginname; break;
                    case Enum.Signer: content = EventLogViResource.Signer; break;
                    case Enum.EmrSignEventLogDelete: content = EventLogViResource.EmrSignEventLogDelete; break;
                    case Enum.PatientSign: content = EventLogViResource.PatientSign; break;
                    case Enum.EmrSignEventLogUpdate: content = EventLogViResource.EmrSignEventLogUpdate; break;
                    case Enum.SignOrder: content = EventLogViResource.SignOrder; break;

                    default: content = defaultViMessage; break;
                }
            }
            else if (Language == LanguageEnum.English)
            {
                switch (enumBC)
                {


                    default: content = defaultEnMessage; break;
                }
            }
            return content;
        }
    }
}
