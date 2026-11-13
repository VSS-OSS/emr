using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrExamCategory
{
    public partial class EmrExamCategoryDAO : EntityBase
    {
        public EMR_EXAM_CATEGORY GetByCode(string code, EmrExamCategorySO search)
        {
            EMR_EXAM_CATEGORY result = null;

            try
            {
                result = GetWorker.GetByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public Dictionary<string, EMR_EXAM_CATEGORY> GetDicByCode(EmrExamCategorySO search, CommonParam param)
        {
            Dictionary<string, EMR_EXAM_CATEGORY> result = new Dictionary<string, EMR_EXAM_CATEGORY>();
            try
            {
                result = GetWorker.GetDicByCode(search, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public bool ExistsCode(string code, long? id)
        {

            try
            {
                return CheckWorker.ExistsCode(code, id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
