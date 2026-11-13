using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.EmrDocumentPairRuleBO.EmrDocumentPairRule.Truncate
{
    class EmrDocumentPairRuleTruncateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data, object beforeUpdate)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_DOCUMENT_PAIR_RULE))
                {
                    result = new EmrDocumentPairRuleTruncateBehaviorEv(param, (EMR_DOCUMENT_PAIR_RULE)data, (EMR_DOCUMENT_PAIR_RULE)beforeUpdate);
                }
                else if (data.GetType() == typeof(List<EMR_DOCUMENT_PAIR_RULE>))
                {
                    result = new EmrDocumentPairRuleTruncateBehaviorListEv(param, (List<EMR_DOCUMENT_PAIR_RULE>)data, (List<EMR_DOCUMENT_PAIR_RULE>)beforeUpdate);
                }
                else if (data.GetType() == typeof(long))
                {
                    result = new EmrDocumentPairRuleTruncateBehaviorId(param, (long)data);
                }
                else if (data.GetType() == typeof(List<long>))
                {
                    result = new EmrDocumentPairRuleTruncateBehaviorListId(param, (List<long>)data);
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
