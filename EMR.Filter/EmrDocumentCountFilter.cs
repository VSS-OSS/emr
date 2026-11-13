using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.Filter
{
    public class EmrDocumentCountFilter
    {
        public string LOGINNAME { get; set; }
        public long? CREATE_DATE__EQUAL { get; set; }
        /// <summary>
        /// Ngay tao (tu)
        /// </summary>
        public long? CREATE_DATE_FROM { get; set; }
        /// <summary>
        /// Ngay tao (den)
        /// </summary>
        public long? CREATE_DATE_TO { get; set; }
        /// <summary>
        /// Da cho vao tu benh an hay chua
        /// </summary>
        public bool? IS_STORE_TIME_NOT_NULL { get; set; }
    }
}
