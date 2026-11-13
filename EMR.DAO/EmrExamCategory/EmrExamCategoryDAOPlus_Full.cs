using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrExamCategory
{
    public partial class EmrExamCategoryDAO : EntityBase
    {
        public List<V_EMR_EXAM_CATEGORY> GetView(EmrExamCategorySO search, CommonParam param)
        {
            List<V_EMR_EXAM_CATEGORY> result = new List<V_EMR_EXAM_CATEGORY>();

            try
            {
                result = GetWorker.GetView(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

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
        
        public V_EMR_EXAM_CATEGORY GetViewById(long id, EmrExamCategorySO search)
        {
            V_EMR_EXAM_CATEGORY result = null;

            try
            {
                result = GetWorker.GetViewById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public V_EMR_EXAM_CATEGORY GetViewByCode(string code, EmrExamCategorySO search)
        {
            V_EMR_EXAM_CATEGORY result = null;

            try
            {
                result = GetWorker.GetViewByCode(code, search);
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
