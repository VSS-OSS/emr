
namespace EMR.Filter
{
    public class EmrDeviceFilter : FilterBase
    {
        public long? VIR_LAST_REGISTER_DATE_TO { get; set; }
        public string DEVICE_CODE { get; set; }
        public string TOKEN_DEVICE { get; set; }
        public EmrDeviceFilter()
            : base()
        {
        }
    }
}
