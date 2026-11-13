using EMR.CheckBusiness.EmrTreatment;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrDocument.Ev;
using EMR.GetManager.GetEmrDocumentScanedBO;
using EMR.GetManager.GetEmrDocumentScanedBO.EmrDocumentScaned.Ev;
using EMR.GetManager.Manager;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EMR.BusinessManager.EmrDocumentScanedBO.EmrDocumentScaned.Scan
{
    class EmrDocumentScanedBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_SCANED> recentDatas = new List<EMR_DOCUMENT_SCANED>();
        private string entity;

        internal EmrDocumentScanedBehaviorEv(string data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentScanedBehaviorEv(CommonParam param, string data)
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
                    resultData = this.recentDatas;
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
                EMR_TREATMENT treatment = null;
                bool valid = true;
                valid = valid && IsNotNull(this.entity);
                //valid = valid && EmrTreatmentCheckVerifyCode.Verify(param, this.entity, ref treatment);
                if (valid)
                {
                    EmrTreatmentCheckVerifyCode.Verify(new CommonParam(), this.entity, ref treatment);

                    EmrDocumentScanedFilterQuery filter = new EmrDocumentScanedFilterQuery();
                    filter.TREATMENT_CODE__EXACT = this.entity;
                    List<EMR_DOCUMENT_SCANED> listData = new GetEmrDocumentScanedBusiness(null).Get<List<EMR_DOCUMENT_SCANED>>(filter);
                    if (IsNotNullOrEmpty(listData))
                    {
                        recentDatas.AddRange(listData);
                    }

                    EmrDocumentFilterQuery docFilter = new EmrDocumentFilterQuery();
                    docFilter.TREATMENT_CODE__EXACT = this.entity;
                    List<EMR_DOCUMENT> allDocument = new GetDocumentBusiness().Get<List<EMR_DOCUMENT>>(docFilter);

                    List<EMR_DOCUMENT_SCANED> createData = null;
                    List<Inventec.Fss.Utility.FileUploadInfo> fileScan = Inventec.Fss.Client.FileScan.GetFile(Constant.APPLICATION_CODE, this.entity);
                    if (IsNotNullOrEmpty(fileScan))
                    {
                        createData = new List<EMR_DOCUMENT_SCANED>();
                        foreach (var item in fileScan)
                        {
                            string ext = System.IO.Path.GetExtension(item.Url);
                            if (String.IsNullOrWhiteSpace(ext) || !ext.ToLower().Contains("pdf"))
                            {
                                continue;
                            }
                            if (IsNotNullOrEmpty(listData) && listData.Exists(o => o.URL == item.Url))
                            {
                                continue;
                            }
                            if (IsNotNullOrEmpty(allDocument) && allDocument.Exists(o => o.LAST_VERSION_URL == item.Url))
                            {
                                continue;
                            }
                            EMR_DOCUMENT_SCANED file = new EMR_DOCUMENT_SCANED();
                            file.TREATMENT_CODE = this.entity;
                            file.TREATMENT_ID = IsNotNull(treatment) ? (long?)treatment.ID : null;
                            file.FILE_NAME = item.OriginalName;
                            file.URL = item.Url;
                            createData.Add(file);
                        }
                    }

                    if (IsNotNullOrEmpty(createData))
                    {
                        if (!DAOWorker.EmrDocumentScanedDAO.CreateList(createData))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrDocumentScaned_ThemMoiThatBai);
                            throw new Exception("Tao EMR_DOCUMENT_SCANED that bai");
                        }

                        recentDatas.AddRange(createData);
                    }

                    result = true;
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
                if (IsNotNullOrEmpty(this.recentDatas))
                {
                    if (!DAOWorker.EmrDocumentScanedDAO.TruncateList(this.recentDatas))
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
