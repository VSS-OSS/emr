using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.TDO
{
    public class SignerTDO
    {
        public long Id { get; set; }
        public string Loginname { get; set; }
        public string Username { get; set; }
        public string Title { get; set; }
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
        public long NumOrder { get; set; }
        public string SerialNumber { get; set; }
        public string CardCode { get; set; }
        public string CmndNumber { get; set; }
        public string PatientCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
