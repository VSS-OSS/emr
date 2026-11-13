
namespace EMR.Filter
{
    public class EmrDocumentTypeFilter : FilterBase
    {
        public string DOCUMENT_TYPE_CODE__EXACT { get; set; }
        public bool? IS_ALLOW_PATIENT_ISSUE { get; set; }

        public EmrDocumentTypeFilter()
            : base()
        {
        }
    }
}
