using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.LibraryEventLog
{
    public partial class EventLog
    {
        public enum Enum
        {
            EmrDocumentEventLogCreate,
            EmrDocumentEventLogDelete,
            EmrDocumentEventLogLock,
            EmrDocumentEventLogUnLock,
            EmrDocumentEventLogUpdate,

            EmrDocumentTypeEventLogCreate,
            EmrDocumentTypeEventLogDelete,
            EmrDocumentTypeEventLogLock,
            EmrDocumentTypeEventLogUnLock,
            EmrDocumentTypeEventLogUpdate,

            EmrSignEventLogCreate,
            EmrSignEventLogDelete,
            EmrSignEventLogLock,
            EmrSignEventLogUnLock,
            EmrSignEventLogUpdate,

            EmrSignerEventLogCreate,
            EmrSignerEventLogDelete,
            EmrSignerEventLogLock,
            EmrSignerEventLogUnLock,
            EmrSignerEventLogUpdate,

            EmrTreatmentEventLogCreate,
            EmrTreatmentEventLogDelete,
            EmrTreatmentEventLogLock,
            EmrTreatmentEventLogUnLock,
            EmrTreatmentEventLogUpdate,

            EmrVersionEventLogCreate,
            EmrVersionEventLogDelete,
            EmrVersionEventLogLock,
            EmrVersionEventLogUnLock,
            EmrVersionEventLogUpdate,

            EmrViewerEventLogCreate,
            EmrViewerEventLogDelete,
            EmrViewerEventLogLock,
            EmrViewerEventLogUnLock,
            EmrViewerEventLogUpdate,

            EmrTreatment_HuyKyDuyetHoSo,
            EmrTreatment_KyDuyetHoSo,
            DocumentName,
            DocumentTypeName,
            DocumentGroupName,
            HisOrder,
            UnSigners,
            Signers,
            CancelLoginname,
            Signer,
            PatientSign,
            SignOrder,
        }
    }
}
