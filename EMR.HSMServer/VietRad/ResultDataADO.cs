using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.HSMServer.VietRad
{
    class ResultDataADO
    {
        /// <summary>
        /// Mô tả chung
        /// </summary>
        public string description { get; set; }

        /// <summary>
        /// Chi tiết lỗi của hàm ký số
        /// </summary>
        public string error { get; set; }

        /// <summary>
        /// Base64 của file office đã có chữ kí 
        /// </summary>
        public object obj { get; set; }

        /// <summary>
        /// Mã lỗi của hàm ký số, 
        /// </summary>
        public int status { get; set; }
    }
}
