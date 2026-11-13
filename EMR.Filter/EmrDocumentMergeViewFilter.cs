using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.Filter
{
    public class EmrDocumentMergeViewFilter
    {
        protected static readonly long NEGATIVE_ID = -1;

        /// <summary>
        /// Truong sap xep (mac dinh: MODIFY_TIME)
        /// </summary>
        public string ORDER_FIELD { get; set; }
        /// <summary>
        /// Chieu sap xep (DESC/ASC, mac dinh DESC)
        /// </summary>
        public string ORDER_DIRECTION { get; set; }

        public string ORDER_FIELD1 { get; set; }
        public string ORDER_DIRECTION1 { get; set; }

        public string ORDER_FIELD2 { get; set; }
        public string ORDER_DIRECTION2 { get; set; }

        public string ORDER_FIELD3 { get; set; }
        public string ORDER_DIRECTION3 { get; set; }

        public string ORDER_FIELD4 { get; set; }
        public string ORDER_DIRECTION4 { get; set; }

        public long? TREATMENT_ID { get; set; }
        public List<long> TREATMENT_IDs { get; set; }

        public long? DOCUMENT_TYPE_ID { get; set; }

        public bool? IS_MERGE { get; set; }
        public bool? IS_MERGE_NAME { get; set; }
        public bool? HAS_NEXT_SIGNER { get; set; }
        public bool? HAS_REJECTER { get; set; }
        public bool? IS_DELETE { get; set; }
        public bool? HAS_NEXT_SIGNER_OR_NOT_SIGNERS { get; set; }
    }
}
