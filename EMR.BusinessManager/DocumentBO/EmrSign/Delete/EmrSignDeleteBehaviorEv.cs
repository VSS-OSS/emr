using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrSign;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.GetManager.GetDocumentBO;
using EMR.BusinessManager.EventLogUtil;

namespace EMR.BusinessManager.DocumentBO.EmrSign.Delete
{
    class EmrSignDeleteBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_SIGN> recentSigns = new List<EMR_SIGN>();
        private EMR_SIGN entity;
        private bool isRun = false;

        internal EmrSignDeleteBehaviorEv(EMR_SIGN data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignDeleteBehaviorEv(CommonParam param, EMR_SIGN data)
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
                EMR_SIGN raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrSignCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrSignCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsUnSigned.Verify(param, raw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_SIGN, EMR_SIGN>();
                    EMR_SIGN before = AutoMapper.Mapper.Map<EMR_SIGN>(raw);

                    if (!DAOWorker.EmrSignDAO.Delete(raw))
                    {
                        throw new Exception("Xoa EMR_SIGN that bai");
                    }
                    result = true;
                    this.recentSigns.Add(before);

                    EMR_DOCUMENT data = new GetDocumentBusiness().Get<EMR_DOCUMENT>(raw.DOCUMENT_ID);
                    EmrSignLog.Delete(data, before, LibraryEventLog.EventLog.Enum.EmrSignEventLogDelete);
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
                if (IsNotNullOrEmpty(this.recentSigns))
                {
                    if (!DAOWorker.EmrSignDAO.UpdateList(this.recentSigns))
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
