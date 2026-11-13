using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.URI
{
    public class EmrDocument
    {
        public const string GET = "api/EmrDocument/Get";
        public const string GET_VIEW = "api/EmrDocument/GetView";
        public const string GET_VIEW_MERGE = "api/EmrDocument/GetViewMerge";
        public const string CREATE_BY_TDO = "api/EmrDocument/CreateByTdo";
        public const string CREATE_AND_SIGN_HSM = "api/EmrDocument/CreateAndSignHsm";
        public const string CREATE_AND_SIGN_USB = "api/EmrDocument/CreateAndSignUsb";
        public const string LOCK = "api/EmrDocument/Lock";
        public const string UNLOCK = "api/EmrDocument/Unlock";
        public const string DELETE = "api/EmrDocument/Delete";
        public const string UPDATE_BY_TDO = "api/EmrDocument/UpdateByTdo";
        public const string GET_COUNT = "api/EmrDocument/GetCount";
        public const string GET_WATERMARK = "api/EmrDocument/GetWatermark";
        public const string CREATE_WITH_FILE = "api/EmrDocument/CreateWithFile";
        public const string GET_FOR_PATIENT = "api/EmrDocument/GetForPatient";
    }
}
