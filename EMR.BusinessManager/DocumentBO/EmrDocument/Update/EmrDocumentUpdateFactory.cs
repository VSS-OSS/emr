using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.TDO;
using EMR.SDO;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Update
{
    class EmrDocumentUpdateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data,object beforeData)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_DOCUMENT))
                {
                    result = new EmrDocumentUpdateBehaviorEv(param, (EMR_DOCUMENT)data, (EMR_DOCUMENT)beforeData);
                }
                else if (data.GetType() == typeof(List<EMR_DOCUMENT>))
                {
                    result = new EmrDocumentUpdateBehaviorListEv(param, (List<EMR_DOCUMENT>)data, (List<EMR_DOCUMENT>)beforeData);
                }
                else if (data.GetType() == typeof(DocumentTDO))
                {
                    result = new EmrDocumentUpdateBehaviorTDO(param, (DocumentTDO)data);
                }
                else if (data.GetType() == typeof(EmrDocumentInfoSDO))
                {
                    result = new EmrDocumentUpdateInfoBehavior(param, (EmrDocumentInfoSDO)data);
                }
                else if (data.GetType() == typeof(DocumentSignatureGeneratorTDO))
                {
                    result = new EmrDocumentUpdatePatientSignBehavior(param, (DocumentSignatureGeneratorTDO)data);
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
