using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using EMR.TDO;

namespace EMR.GetManager.GetDocumentBO
{
    class TypeCollection
    {
        internal static readonly List<Type> EmrDocument = new List<Type>() { typeof(EMR_DOCUMENT), typeof(List<EMR_DOCUMENT>) };
        internal static readonly List<Type> EmrDocumentView = new List<Type>() { typeof(V_EMR_DOCUMENT), typeof(List<V_EMR_DOCUMENT>) };
        internal static readonly List<Type> EmrDocumentType = new List<Type>() { typeof(EMR_DOCUMENT_TYPE), typeof(List<EMR_DOCUMENT_TYPE>) };
        internal static readonly List<Type> EmrSign = new List<Type>() { typeof(EMR_SIGN), typeof(List<EMR_SIGN>) };
        internal static readonly List<Type> EmrSignView = new List<Type>() { typeof(V_EMR_SIGN), typeof(List<V_EMR_SIGN>) };
        internal static readonly List<Type> EmrVersion = new List<Type>() { typeof(EMR_VERSION), typeof(List<EMR_VERSION>) };
        internal static readonly List<Type> EmrRelation = new List<Type>() { typeof(EMR_RELATION), typeof(List<EMR_RELATION>) };
        internal static readonly List<Type> EmrOfflineSign = new List<Type>() { typeof(EMR_OFFLINE_SIGN), typeof(List<EMR_OFFLINE_SIGN>) };
        internal static readonly List<Type> EmrDocumentCountSDO = new List<Type>() { typeof(EmrDocumentCountSDO) };
        internal static readonly List<Type> DocumentPatientTDO = new List<Type>() { typeof(DocumentPatientTDO), typeof(List<DocumentPatientTDO>) };
        internal static readonly List<Type> DocumentTypeTDO = new List<Type>() { typeof(DocumentTypeTDO), typeof(List<DocumentTypeTDO>) };
        internal static readonly List<Type> EmrDocumentWatermarkSDO = new List<Type>() { typeof(EmrDocumentWatermarkSDO) };
        internal static readonly List<Type> EmrDocumentGroup = new List<Type>() { typeof(EMR_DOCUMENT_GROUP), typeof(List<EMR_DOCUMENT_GROUP>) };
        internal static readonly List<Type> EmrAttachment = new List<Type>() { typeof(EMR_ATTACHMENT), typeof(List<EMR_ATTACHMENT>) };
        internal static readonly List<Type> EmrDocumentContent = new List<Type>() { typeof(EMR_DOCUMENT_CONTENT), typeof(List<EMR_DOCUMENT_CONTENT>) };
        internal static readonly List<Type> EmrDocumentCountByHisCodeSDO = new List<Type>() { typeof(CountByHisCodeSDO) };
        internal static readonly List<Type> EmrMediaDocType = new List<Type>() { typeof(EMR_MEDIA_DOC_TYPE), typeof(List<EMR_MEDIA_DOC_TYPE>) };
        internal static readonly List<Type> EmrSignerAuthToken = new List<Type>() { typeof(EMR_SIGNER_AUTH_TOKEN), typeof(List<EMR_SIGNER_AUTH_TOKEN>) };
    }
}
