using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrDocumentType;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrDocumentType.Update
{
    class EmrDocumentTypeUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_TYPE> recentDocumentTypes = new List<EMR_DOCUMENT_TYPE>();
        private EMR_DOCUMENT_TYPE entity;
        private EMR_DOCUMENT_TYPE before;
        private bool isRun = false;

        internal EmrDocumentTypeUpdateBehaviorEv(EMR_DOCUMENT_TYPE data, EMR_DOCUMENT_TYPE beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrDocumentTypeUpdateBehaviorEv(CommonParam param, EMR_DOCUMENT_TYPE data, EMR_DOCUMENT_TYPE beforeUpdate)
            : base(param)
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        bool IExecute.Run()
        {
            return this.Run();
        }

        bool IExecute.Run(ref object resultData)
        {
            bool result = false;
            try
            {
                if (this.Run())
                {
                    resultData = this.entity;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                resultData = null;
            }
            return result;
        }

        private bool Run()
        {
            bool result = false;
            try
            {
                if (this.isRun)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__NghiepVuDaDuocXuLy);
                    LogSystem.Error("Nghiep vu da duoc xu ly, khong cho phep xu ly lai");
                    return false;
                }
                this.isRun = true;
                bool valid = true;
                EMR_DOCUMENT_TYPE raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrDocumentTypeCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrDocumentTypeCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrDocumentTypeCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrDocumentTypeCheckVerifyExistsCode.Verify(param, this.entity.DOCUMENT_TYPE_CODE, this.entity.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrDocumentTypeDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrDocumentType__SuaThatBai);
                        throw new Exception("Sua EMR_DOCUMENT_TYPE that bai");
                    }
                    result = true;
                    this.recentDocumentTypes.Add(raw);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        void IExecute.Rollback()
        {
            this.RollbackData();
        }

        private void RollbackData()
        {
            try
            {
                if (IsNotNullOrEmpty(this.recentDocumentTypes))
                {
                    if (!DAOWorker.EmrDocumentTypeDAO.UpdateList(this.recentDocumentTypes))
                    {
                        LogSystem.Warn("Rollback that bai. Kiem tra lai du lieu");
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
