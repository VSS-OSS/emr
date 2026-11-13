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

namespace EMR.BusinessManager.DocumentBO.EmrDocumentType.Delete
{
    class EmrDocumentTypeDeleteBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_TYPE> recentDocumentTypes = new List<EMR_DOCUMENT_TYPE>();
        private List<EMR_DOCUMENT_TYPE> entity;
        private bool isRun = false;

        internal EmrDocumentTypeDeleteBehaviorListEv(List<EMR_DOCUMENT_TYPE> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentTypeDeleteBehaviorListEv(CommonParam param, List<EMR_DOCUMENT_TYPE> data)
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
                List<EMR_DOCUMENT_TYPE> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrDocumentTypeCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                valid = valid && EmrDocumentTypeCheckVerifyIsUnlock.Verify(param, listRaw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_DOCUMENT_TYPE, EMR_DOCUMENT_TYPE>();
                    List<EMR_DOCUMENT_TYPE> befores = AutoMapper.Mapper.Map<List<EMR_DOCUMENT_TYPE>>(listRaw);

                    if (!DAOWorker.EmrDocumentTypeDAO.DeleteList(listRaw))
                    {
                        throw new Exception("Xoa EMR_DOCUMENT_TYPE that bai");
                    }
                    result = true;
                    this.recentDocumentTypes.AddRange(befores);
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
