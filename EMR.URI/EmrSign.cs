using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.URI
{
    public class EmrSign
    {
        public const string GET = "api/EmrSign/Get";
        public const string GET_VIEW = "api/EmrSign/GetView";
        public const string CREATE = "api/EmrSign/Create";
        public const string UPDATE = "api/EmrSign/Update";
        public const string LOCK = "api/EmrSign/Lock";
        public const string UNLOCK = "api/EmrSign/Unlock";
        public const string DELETE = "api/EmrSign/Delete";
        public const string UPDATE_LIST = "api/EmrSign/UpdateList";
        public const string CREATE_LIST = "api/EmrSign/CreateList";
        public const string SIGN_PDF_HSM = "api/EmrSign/SignPdfHsm";
        public const string SIGN_PDF_USB = "api/EmrSign/SignPdfUsb";
        public const string REJECT = "api/EmrSign/Reject";
        public const string DELETE_LIST = "api/EmrSign/DeleteList";
        public const string FINISH = "api/EmrSign/Finish";
        public const string UPDATE_SDO = "api/EmrSign/UpdateSdo";
        public const string CANCEL = "api/EmrSign/Cancel";
        public const string GET_SIGN_POSITION_BY_DOCUMENTS = "api/EmrSign/GetSignPositionByDocuments";
        public const string PATIENT_ADD_AND_SIGN_PDF = "api/EmrSign/PatientAddAndSignPdf";
        public const string SIGN_XML_BHYT = "api/EmrSign/SignXmlBhyt";
        public const string SIGN_XML_09_BH = "api/EmrSign/SignXml09Bh";
    }
}
