using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrExamCategory
{
    public partial class EmrExamCategoryDAO : EntityBase
    {
        private EmrExamCategoryCreate CreateWorker
        {
            get
            {
                return (EmrExamCategoryCreate)Worker.Get<EmrExamCategoryCreate>();
            }
        }
        private EmrExamCategoryUpdate UpdateWorker
        {
            get
            {
                return (EmrExamCategoryUpdate)Worker.Get<EmrExamCategoryUpdate>();
            }
        }
        private EmrExamCategoryDelete DeleteWorker
        {
            get
            {
                return (EmrExamCategoryDelete)Worker.Get<EmrExamCategoryDelete>();
            }
        }
        private EmrExamCategoryTruncate TruncateWorker
        {
            get
            {
                return (EmrExamCategoryTruncate)Worker.Get<EmrExamCategoryTruncate>();
            }
        }
        private EmrExamCategoryGet GetWorker
        {
            get
            {
                return (EmrExamCategoryGet)Worker.Get<EmrExamCategoryGet>();
            }
        }
        private EmrExamCategoryCheck CheckWorker
        {
            get
            {
                return (EmrExamCategoryCheck)Worker.Get<EmrExamCategoryCheck>();
            }
        }

        public bool Create(EMR_EXAM_CATEGORY data)
        {
            bool result = false;
            try
            {
                result = CreateWorker.Create(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool CreateList(List<EMR_EXAM_CATEGORY> listData)
        {
            bool result = false;
            try
            {
                result = CreateWorker.CreateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Update(EMR_EXAM_CATEGORY data)
        {
            bool result = false;
            try
            {
                result = UpdateWorker.Update(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool UpdateList(List<EMR_EXAM_CATEGORY> listData)
        {
            bool result = false;
            try
            {
                result = UpdateWorker.UpdateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Delete(EMR_EXAM_CATEGORY data)
        {
            bool result = false;
            try
            {
                result = DeleteWorker.Delete(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool DeleteList(List<EMR_EXAM_CATEGORY> listData)
        {
            bool result = false;

            try
            {
                result = DeleteWorker.DeleteList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Truncate(EMR_EXAM_CATEGORY data)
        {
            bool result = false;
            try
            {
                result = TruncateWorker.Truncate(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool TruncateList(List<EMR_EXAM_CATEGORY> listData)
        {
            bool result = false;
            try
            {
                result = TruncateWorker.TruncateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public List<EMR_EXAM_CATEGORY> Get(EmrExamCategorySO search, CommonParam param)
        {
            List<EMR_EXAM_CATEGORY> result = new List<EMR_EXAM_CATEGORY>();
            try
            {
                result = GetWorker.Get(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }

        public EMR_EXAM_CATEGORY GetById(long id, EmrExamCategorySO search)
        {
            EMR_EXAM_CATEGORY result = null;
            try
            {
                result = GetWorker.GetById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public bool IsUnLock(long id)
        {
            try
            {
                return CheckWorker.IsUnLock(id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
