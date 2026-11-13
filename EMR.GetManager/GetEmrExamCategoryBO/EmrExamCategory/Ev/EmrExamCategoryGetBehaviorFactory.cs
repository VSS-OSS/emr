using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.UTILITY;

namespace EMR.GetManager.GetEmrExamCategoryBO.EmrExamCategory.Ev
{
    class EmrExamCategoryGetBehaviorFactory
    {
        internal static IGet MakeIGet(CommonParam param, object filter)
        {
            IGet result = null;
            try
            {
                if (filter.GetType() == typeof(long))
                {
                    result = new EmrExamCategoryGetBehaviorId(param, (long)filter);
                }
                else if (filter.GetType() == typeof(List<long>))
                {
                    result = new EmrExamCategoryGetBehaviorListId(param, (List<long>)filter);
                }
                else if (filter.GetType() == typeof(EmrExamCategoryFilterQuery))
                {
                    result = new EmrExamCategoryGetBehaviorFilterQuery(param, (EmrExamCategoryFilterQuery)filter);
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
