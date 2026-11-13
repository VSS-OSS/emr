using EMR.UTILITY;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetDocumentBO.EmrDocumentType.Tdo
{
    class EmrDocumentTypeGetTdoFactory
    {
        internal static IGet MakeIGet(CommonParam param, object filter)
        {
            IGet result = null;
            try
            {
                // Dau vao rong: lay toan bo danh muc dang hoat dong, khong phu thuoc filter.
                result = new EmrDocumentTypeGetTdo(param);
                if (result == null) throw new NullReferenceException();
            }
            catch (NullReferenceException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__FactoryKhoiTaoDoiTuongThatBai);
                LogSystem.Error("Factory khong khoi tao duoc doi tuong. EmrDocumentTypeGetTdo" + LogUtil.TraceData("filter", filter), ex);
                result = null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
