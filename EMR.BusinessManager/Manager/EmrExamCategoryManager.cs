using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.BusinessManager.EmrExamCategoryBO;
using EMR.EFMODEL.DataModels;
using EMR.SDO;

namespace EMR.BusinessManager.Manager
{
    public partial class EmrExamCategoryManager : ManagerBase
    {
        public EmrExamCategoryManager(CommonParam param)
            : base(param)
        {

        }


        public object Create(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                EmrExamCategoryBusinessObject bo = new EmrExamCategoryBusinessObject();
                if (!bo.Create<EMR_EXAM_CATEGORY>(data, ref result))
                {
                    result = null;
                }
                CopyCommonParamInfo(bo);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        public object Update(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                EmrExamCategoryBusinessObject bo = new EmrExamCategoryBusinessObject();
                if (bo.Update<EMR_EXAM_CATEGORY>(data, null))
                {
                    result = data;
                }
                CopyCommonParamInfo(bo);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        public object Lock(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                EmrExamCategoryBusinessObject bo = new EmrExamCategoryBusinessObject();
                if (bo.Lock<EMR_EXAM_CATEGORY>(data))
                {
                    result = data;
                }
                CopyCommonParamInfo(bo);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        public object Unlock(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                EmrExamCategoryBusinessObject bo = new EmrExamCategoryBusinessObject();
                if (bo.Unlock<EMR_EXAM_CATEGORY>(data))
                {
                    result = data;
                }
                CopyCommonParamInfo(bo);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        public bool Delete(object data)
        {
            bool result = false;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                EmrExamCategoryBusinessObject bo = new EmrExamCategoryBusinessObject();
                if (bo.Truncate<EMR_EXAM_CATEGORY>(data, null))
                {
                    result = true;
                }
                CopyCommonParamInfo(bo);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        public object SaveAll(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                EmrExamCategoryBusinessObject bo = new EmrExamCategoryBusinessObject(param);
                if (!bo.SaveAll<EmrExamCategorySaveAllSDO>(data, ref result))
                {
                    result = null;
                }
                CopyCommonParamInfo(bo);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
