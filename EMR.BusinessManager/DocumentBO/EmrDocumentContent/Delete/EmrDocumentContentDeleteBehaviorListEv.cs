using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrDocumentContent;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrDocumentContent.Delete
{
    class EmrDocumentContentDeleteBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_CONTENT> recentDocumentGroups = new List<EMR_DOCUMENT_CONTENT>();
        private List<EMR_DOCUMENT_CONTENT> entity;
        private bool isRun = false;

        internal EmrDocumentContentDeleteBehaviorListEv(List<EMR_DOCUMENT_CONTENT> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentContentDeleteBehaviorListEv(CommonParam param, List<EMR_DOCUMENT_CONTENT> data)
            : base(param)
        {
            this.entity = data;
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
                List<EMR_DOCUMENT_CONTENT> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrDocumentContentCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                valid = valid && EmrDocumentContentCheckVerifyIsUnlock.Verify(param, listRaw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_DOCUMENT_CONTENT, EMR_DOCUMENT_CONTENT>();
                    List<EMR_DOCUMENT_CONTENT> befores = AutoMapper.Mapper.Map<List<EMR_DOCUMENT_CONTENT>>(listRaw);

                    if (!DAOWorker.EmrDocumentContentDAO.DeleteList(listRaw))
                    {
                        throw new Exception("Xoa EMR_DOCUMENT_CONTENT that bai");
                    }
                    result = true;
                    this.recentDocumentGroups.AddRange(befores);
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
                if (IsNotNullOrEmpty(this.recentDocumentGroups))
                {
                    if (!DAOWorker.EmrDocumentContentDAO.UpdateList(this.recentDocumentGroups))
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
