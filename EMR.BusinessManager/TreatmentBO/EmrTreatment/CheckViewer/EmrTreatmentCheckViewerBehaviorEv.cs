using EMR.CheckBusiness.EmrTreatment;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetTreatmentBO;
using EMR.GetManager.GetTreatmentBO.EmrViewer.Ev;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.TreatmentBO.EmrTreatment.CheckViewer
{
    class EmrTreatmentCheckViewerBehaviorEv : BusinessBase, IExecute
    {
        private TreatmentCheckViewerSDO entity;
        private bool isRun = false;

        internal EmrTreatmentCheckViewerBehaviorEv(TreatmentCheckViewerSDO data)
            : base()
        {
            this.entity = data;
        }

        internal EmrTreatmentCheckViewerBehaviorEv(CommonParam param, TreatmentCheckViewerSDO data)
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

                EMR_TREATMENT raw = new EMR_TREATMENT();
                valid = valid && IsNotNull(this.entity);
                //valid = valid && IsNotNull(this.entity.DepartmentCode);
                //valid = valid && IsNotNull(this.entity.RoomCode);
                if (this.entity.TreatmentId > 0)
                {
                    valid = valid && EmrTreatmentCheckVerifyIsUnlock.Verify(param, this.entity.TreatmentId, ref raw);
                }
                else
                {
                    valid = valid && EmrTreatmentCheckVerifyCode.Verify(param, this.entity.TreatmentCode, ref raw);
                }
                if (this.entity.IsRoomLT)
                {
                    return true;
                }
                if (valid)
                {
                    //if (!String.IsNullOrWhiteSpace(raw.DATA_STORE_CODE) && raw.DATA_STORE_CODE.ToLower() == this.entity.RoomCode.ToLower())
                    if (!string.IsNullOrWhiteSpace(raw.DATA_STORE_CODE) && !string.IsNullOrWhiteSpace(this.entity.RoomCode) && string.Equals(raw.DATA_STORE_CODE, this.entity.RoomCode, StringComparison.OrdinalIgnoreCase))
                    {
                        result = true;
                    }
                    //else if (!String.IsNullOrWhiteSpace(raw.CURRENT_DEPARTMENT_CODE) && raw.CURRENT_DEPARTMENT_CODE.ToLower() == this.entity.DepartmentCode.ToLower() && (!raw.OUT_TIME.HasValue || !raw.STORE_TIME.HasValue))
                    else if (!string.IsNullOrWhiteSpace(raw.CURRENT_DEPARTMENT_CODE) && !string.IsNullOrWhiteSpace(this.entity.DepartmentCode) && string.Equals(raw.CURRENT_DEPARTMENT_CODE, this.entity.DepartmentCode, StringComparison.OrdinalIgnoreCase) && (!raw.OUT_TIME.HasValue || !raw.STORE_TIME.HasValue))
                    {
                        result = true;
                    }
                    else if (raw.STORE_TIME.HasValue)
                    {
                        var loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();

                        EmrViewerFilterQuery viewerFiler = new EmrViewerFilterQuery();
                        viewerFiler.REQUEST_LOGINNAME__EXACT = loginName;
                        viewerFiler.TREATMENT_ID = raw.ID;
                        var listViewer = new GetTreatmentBusiness().Get<List<EMR_VIEWER>>(viewerFiler);
                        if (listViewer != null && listViewer.Count > 0)
                        {
                            foreach (var item in listViewer)
                            {
                                if (item.FINISH_TIME.HasValue && item.APPROVAL_TIME.HasValue)
                                {
                                    long now = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now) ?? 99999999999999;
                                    if (item.FINISH_TIME.Value > now)
                                    {
                                        result = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        result = true;
                    }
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
            //this.RollbackData();
        }
    }
}
