using EMR.UTILITY;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetDocumentBO.EmrDocument.V
{
    class EmrDocumentGetViewBehaviorFactory
    {
        internal static IGet MakeIGet(CommonParam param, object filter)
        {
            IGet result = null;
            try
            {
                if (filter.GetType() == typeof(long))
                {
                    result = new EmrDocumentGetViewBehaviorId(param, (long)filter);
                }
                else if (filter.GetType() == typeof(List<long>))
                {
                    result = new EmrDocumentGetViewBehaviorListId(param, (List<long>)filter);
                }
                else if (filter.GetType() == typeof(string))
                {
                    result = new EmrDocumentGetViewBehaviorCode(param, filter.ToString());
                }
                else if (filter.GetType() == typeof(EmrDocumentViewFilterQuery))
                {
                    result = new EmrDocumentGetViewBehaviorFilterQuery(param, (EmrDocumentViewFilterQuery)filter);
                }
                else if (filter.GetType() == typeof(EmrDocumentMergeViewFilterQuery))
                {
                    result = new EmrDocumentGetViewBehaviorMergeFilterQuery(param, (EmrDocumentMergeViewFilterQuery)filter);
                }
                if (result == null) throw new NullReferenceException();
            }
            catch (NullReferenceException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__FactoryKhoiTaoDoiTuongThatBai);
                LogSystem.Error("Factory khong khoi tao duoc doi tuong." + filter.GetType().ToString() + LogUtil.TraceData("filter", filter), ex);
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
