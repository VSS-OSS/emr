using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.HSMServer
{
    public interface IHSMServer
    {
        bool CheckSignOffline(object[] data);
        string GetCertificate();
        string SignHash(string hashData);
        string SignXml(string xmlData);
    }
}
