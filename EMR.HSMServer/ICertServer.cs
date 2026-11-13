using EMR.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.HSMServer
{
    public interface ICertServer
    {
        CmcCertInfo GetCertificate();
        bool ChangeActive();
        CmcCertInfo Register(EmrPatientCertificateRegisterSDO registerData);
    }
}
