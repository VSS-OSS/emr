
namespace EMR.Filter
{
    public class EmrDocumentScanedFilter : FilterBase
    {
        public string TREATMENT_CODE__EXACT { get; set; }

        public long? TREATMENT_ID { get; set; }

        public EmrDocumentScanedFilter()
            : base()
        {
        }
    }
}
