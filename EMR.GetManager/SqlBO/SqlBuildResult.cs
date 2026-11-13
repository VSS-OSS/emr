using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.SqlBO
{
    [Obsolete("Chuyen sang dung SqlBuildResult trong DAO")]
    public class SqlBuildResult
    {
        public List<string> Conditions { get; set; }
        public Dictionary<string, object> Parameters { get; set; }

        public SqlBuildResult()
        {
            Conditions = new List<string>();
            Parameters = new Dictionary<string, object>();
        }
    }
}
