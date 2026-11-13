using EMR.CheckBusiness.EmrDocument;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Update.Disissued
{
    class EmrDocumentUpdateDisissuedBehaviorId : BusinessBase, IExecute
    {
        private EMR_DOCUMENT recentDocument;
        private long entity;
        private bool isRun = false;

        internal EmrDocumentUpdateDisissuedBehaviorId(long data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentUpdateDisissuedBehaviorId(CommonParam param, long data)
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
                    resultData = this.recentDocument;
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
                EMR_DOCUMENT raw = null;
                valid = valid && IsGreaterThanZero(this.entity);
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, this.entity, ref raw);
                valid = valid && EmrDocumentCheckVerifyIsDisissued.Verify(param, raw);
                if (valid)
                {
                    raw.IS_PATIENT_ISSUED = null;
                    if (!DAOWorker.EmrDocumentDAO.Update(raw))
                    {
                        throw new Exception("cap nhat EMR_DOCUMENT that bai");
                    }
                    result = true;
                    this.recentDocument = raw;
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

        }
    }
}
