using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.EventLogUtil
{
    [AttributeUsage(AttributeTargets.Field)]
    public class SimpleEventKey : Attribute
    {
        public const string PATIENT_CODE = "PATIENT_CODE";
        public const string TREATMENT_CODE = "TREATMENT_CODE";
        public const string DOCUMENT_CODE = "DOCUMENT_CODE";
        public const string HIS_CODE = "HIS_CODE";
        public const string FORMAT_EDIT = "{0}: {1} => {2}";
        public const string FORMAT_VALUE = "{0}: {1}";

        public string Key { get; set; } //gia tri khai bao trong message mẫu
        public string Value { get; set; } //gia tri se duoc replace vào "key" de ghi vao log

        public SimpleEventKey(string key, string value)
        {
            this.Value = value;
            this.Key = key;
        }

        public SimpleEventKey(string key)
        {
            this.Value = key;//mac dinh key va value giong nhau
            this.Key = key;
        }
    }
}
