using EMR.BusinessManager.DocumentBO.EmrSign.SignXml09Bh;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrSign.SignPdf
{
    class EmrSignPdfBehaviorFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EmrSignHsmSDO))
                {
                    result = new EmrSignHsmPdfBehaviorSDO(param, (EmrSignHsmSDO)data);
                }
                else if (data.GetType() == typeof(EmrSignUsbSDO))
                {
                    result = new EmrSignUsbPdfBehaviorSDO(param, (EmrSignUsbSDO)data);
                }
                else if (data.GetType() == typeof(EmrSignSimCaSDO))
                {
                    result = new EmrSignSimCaPdfBehaviorSDO(param, (EmrSignSimCaSDO)data);
                }
                else if (data.GetType() == typeof(SignXmlBhytSDO))
                {
                    result = new EmrSignXmlBhytBehaviorSDO(param, (SignXmlBhytSDO)data);
                }
                else if (data.GetType() == typeof(SignXml09BhSDO))
                {
                    result = new EmrSignXml09BhBehaviorSDO(param, (SignXml09BhSDO)data);
                }
                if (result == null) throw new NullReferenceException();
            }
            catch (NullReferenceException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__FactoryKhoiTaoDoiTuongThatBai);
                LogSystem.Error("Factory khong khoi tao duoc doi tuong." + data.GetType().ToString() + LogUtil.TraceData("data", data), ex);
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
