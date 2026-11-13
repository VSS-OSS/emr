using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrOfflineSign;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrOfflineSign.Delete
{
    class EmrOfflineSignDeleteBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_OFFLINE_SIGN> recentOfflineSigns = new List<EMR_OFFLINE_SIGN>();
        private List<EMR_OFFLINE_SIGN> entity;
        private bool isRun = false;

        internal EmrOfflineSignDeleteBehaviorListEv(List<EMR_OFFLINE_SIGN> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrOfflineSignDeleteBehaviorListEv(CommonParam param, List<EMR_OFFLINE_SIGN> data)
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
                List<EMR_OFFLINE_SIGN> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrOfflineSignCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                valid = valid && EmrOfflineSignCheckVerifyIsUnlock.Verify(param, listRaw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_OFFLINE_SIGN, EMR_OFFLINE_SIGN>();
                    List<EMR_OFFLINE_SIGN> befores = AutoMapper.Mapper.Map<List<EMR_OFFLINE_SIGN>>(listRaw);

                    if (!DAOWorker.EmrOfflineSignDAO.DeleteList(listRaw))
                    {
                        throw new Exception("Xoa EMR_OFFLINE_SIGN that bai");
                    }
                    result = true;
                    this.recentOfflineSigns.AddRange(befores);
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
                if (IsNotNullOrEmpty(this.recentOfflineSigns))
                {
                    if (!DAOWorker.EmrOfflineSignDAO.UpdateList(this.recentOfflineSigns))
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
