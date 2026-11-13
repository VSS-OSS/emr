using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrDocumentPairRule
{
    public partial class EmrDocumentPairRuleDAO : EntityBase
    {
        private EmrDocumentPairRuleCreate CreateWorker
        {
            get
            {
                return (EmrDocumentPairRuleCreate)Worker.Get<EmrDocumentPairRuleCreate>();
            }
        }
        private EmrDocumentPairRuleUpdate UpdateWorker
        {
            get
            {
                return (EmrDocumentPairRuleUpdate)Worker.Get<EmrDocumentPairRuleUpdate>();
            }
        }
        private EmrDocumentPairRuleDelete DeleteWorker
        {
            get
            {
                return (EmrDocumentPairRuleDelete)Worker.Get<EmrDocumentPairRuleDelete>();
            }
        }
        private EmrDocumentPairRuleTruncate TruncateWorker
        {
            get
            {
                return (EmrDocumentPairRuleTruncate)Worker.Get<EmrDocumentPairRuleTruncate>();
            }
        }
        private EmrDocumentPairRuleGet GetWorker
        {
            get
            {
                return (EmrDocumentPairRuleGet)Worker.Get<EmrDocumentPairRuleGet>();
            }
        }
        private EmrDocumentPairRuleCheck CheckWorker
        {
            get
            {
                return (EmrDocumentPairRuleCheck)Worker.Get<EmrDocumentPairRuleCheck>();
            }
        }

        public bool Create(EMR_DOCUMENT_PAIR_RULE data)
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

        public bool CreateList(List<EMR_DOCUMENT_PAIR_RULE> listData)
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

        public bool Update(EMR_DOCUMENT_PAIR_RULE data)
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

        public bool UpdateList(List<EMR_DOCUMENT_PAIR_RULE> listData)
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

        public bool Delete(EMR_DOCUMENT_PAIR_RULE data)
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

        public bool DeleteList(List<EMR_DOCUMENT_PAIR_RULE> listData)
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

        public bool Truncate(EMR_DOCUMENT_PAIR_RULE data)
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

        public bool TruncateList(List<EMR_DOCUMENT_PAIR_RULE> listData)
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

        public List<EMR_DOCUMENT_PAIR_RULE> Get(EmrDocumentPairRuleSO search, CommonParam param)
        {
            List<EMR_DOCUMENT_PAIR_RULE> result = new List<EMR_DOCUMENT_PAIR_RULE>();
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

        public EMR_DOCUMENT_PAIR_RULE GetById(long id, EmrDocumentPairRuleSO search)
        {
            EMR_DOCUMENT_PAIR_RULE result = null;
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
