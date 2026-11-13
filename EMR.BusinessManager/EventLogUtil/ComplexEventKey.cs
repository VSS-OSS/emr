using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.EventLogUtil
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ComplexEventKey : Attribute
    {
        public string Value { get; set; }

        public ComplexEventKey(string value)
        {
            this.Value = value;
        }
    }
}
