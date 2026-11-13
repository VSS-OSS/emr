using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager
{
    public interface IExecute
    {
        bool Run();

        bool Run(ref object resultData);

        void Rollback();
    }
}
