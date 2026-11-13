using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class MediRecordCheckingResultSDO
    {
        public List<V_EMR_DOCUMENT> SignatureMissingDocuments { get; set; }
        public List<string> MandatoryMissingDocuments { get; set; }
    }
}
