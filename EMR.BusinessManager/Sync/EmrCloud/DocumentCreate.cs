using EMR.ApiConsumerManager;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.TDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EMR.BusinessManager.Sync.EmrCloud
{
    class DocumentCreate : BusinessBase
    {
        internal DocumentCreate()
            : base()
        {

        }

        internal DocumentCreate(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(EMR_DOCUMENT rawData)
        {
            try
            {
                Thread thread = new Thread(new ParameterizedThreadStart(this.ThreadProcessDocumentEmrCloud));
                thread.Start(rawData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
            return true;
        }

        private void ThreadProcessDocumentEmrCloud(object obj)
        {
            try
            {
                if (obj != null && EMR.ConfigManager.CommonCFG.HAS_EMR_CLOUD_CONNECTION_INFO)
                {
                    EMR_DOCUMENT emrDocument = (EMR_DOCUMENT)obj;
                    //ký hết mới gửi
                    if (String.IsNullOrWhiteSpace(emrDocument.NEXT_SIGNER)
                        && !emrDocument.NEXT_FLOW_ID.HasValue
                        && !String.IsNullOrWhiteSpace(emrDocument.SIGNERS)
                        && !String.IsNullOrWhiteSpace(emrDocument.LAST_JSON_VERSION_URL))
                    {
                        DocumentTDO tdo = new DocumentTDO();
                        tdo.DocumentCode = "";
                        tdo.DocumentName = emrDocument.DOCUMENT_NAME;
                        tdo.DocumentId = emrDocument.DOCUMENT_CLOUD_ID;
                        tdo.TreatmentCode = emrDocument.TREATMENT_CODE;
                        tdo.DocumentTypeId = emrDocument.DOCUMENT_TYPE_ID;
                        tdo.DocumentGroupId = emrDocument.DOCUMENT_GROUP_ID;
                        tdo.HisCode = emrDocument.HIS_CODE;
                        tdo.IsCapture = emrDocument.IS_CAPTURE == Constant.IS_TRUE;
                        tdo.MergeCode = emrDocument.MERGE_CODE;
                        tdo.OriginalHigh = emrDocument.ORIGINAL_HIGH;
                        if (emrDocument.IS_SIGN_PARALLEL.HasValue)
                        {
                            tdo.IsSignParallel = emrDocument.IS_SIGN_PARALLEL == Constant.IS_TRUE;
                        }
                        tdo.DocumentTime = emrDocument.DOCUMENT_TIME;
                        tdo.Loginname = emrDocument.CREATOR;
                        tdo.HisOrder = emrDocument.HIS_ORDER;
                        tdo.DependentCode = emrDocument.DEPENDENT_CODE;
                        tdo.ParentDependentCode = emrDocument.PARENT_DEPENDENT_CODE;
                        tdo.AttachmentCount = emrDocument.ATTACHMENT_COUNT;
                        tdo.DepartmentCode = emrDocument.DEPARTMENT_CODE;
                        tdo.PaperName = emrDocument.PAPER_NAME;
                        tdo.RawKind = emrDocument.RAW_KIND;
                        tdo.Width = emrDocument.WIDTH;
                        tdo.Height = emrDocument.HEIGHT;
                        tdo.IsOutsideTreatment = emrDocument.IS_OUTSIDE_TREATMENT == Constant.IS_TRUE;
                        tdo.MediOrgCode = emrDocument.MEDI_ORG_CODE;
                        tdo.FileType = FileType.JSON;

                        //Cần đọc file pdf để lấy ra ảnh chữ ký của tất cả người đã ký và truyền lên ảnh dạng base64

                        EmrSignFilterQuery filter = new EmrSignFilterQuery();
                        filter.DOCUMENT_ID = emrDocument.ID;
                        var listSign = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(filter);
                        if (IsNotNullOrEmpty(listSign))
                        {
                            tdo.Signs = new List<SignTDO>();
                            listSign = listSign.OrderBy(o => o.NUM_ORDER).ToList();
                            foreach (var item in listSign)
                            {
                                SignTDO sign = new SignTDO();
                                sign.NumOrder = item.NUM_ORDER;
                                sign.Loginname = item.LOGINNAME;
                                sign.Username = item.USERNAME;
                                sign.SignTime = item.SIGN_TIME;
                                sign.DepartmentCode = item.DEPARTMENT_CODE;
                                sign.DepartmentName = item.DEPARTMENT_NAME;
                                sign.Title = item.TITLE;
                                sign.PatientCode = item.PATIENT_CODE;
                                sign.FirstName = item.FIRST_NAME;
                                sign.LastName = item.LAST_NAME;
                                sign.SerialNumber = item.PCA_SERIAL;
                                sign.CardCode = item.CARD_CODE;
                                sign.ServiceCode = item.SERVICE_CODE;
                                sign.RelationPeopleName = item.RELATION_PEOPLE_NAME;
                                sign.RelationName = item.RELATION_NAME;
                                sign.FlowId = item.FLOW_ID;
                                sign.RoomCode = item.ROOM_CODE;
                                sign.RoomName = item.ROOM_NAME;
                                sign.RoomTypeCode = item.ROOM_TYPE_CODE;
                                sign.LinkCode = item.LINK_CODE;
                                sign.IsSigned = item.SIGN_TIME.HasValue;
                                sign.Description = item.DESCRIPTION;

                                tdo.Signs.Add(sign);
                            }
                        }

                        if (!String.IsNullOrWhiteSpace(emrDocument.HEADER_URL))
                        {
                            MemoryStream stream = Inventec.Fss.Client.FileDownload.GetFile(emrDocument.HEADER_URL);
                            if (stream != null && stream.Length > 0)
                            {
                                tdo.Base64Header = EMR.UTILITY.ConvertUtil.StreamToBase64(stream);
                            }
                            else
                            {
                                Inventec.Common.Logging.LogSystem.Error("emrDocument.HEADER_URL not null but steam null:" + emrDocument.HEADER_URL);
                            }
                        }

                        tdo.OriginalVersion = new VersionTDO();
                        MemoryStream streamJson = Inventec.Fss.Client.FileDownload.GetFile(emrDocument.LAST_JSON_VERSION_URL);
                        if (streamJson != null && streamJson.Length > 0)
                        {
                            tdo.OriginalVersion.Base64DataJson = EMR.UTILITY.ConvertUtil.StreamToBase64(streamJson);
                        }
                        else
                        {
                            Inventec.Common.Logging.LogSystem.Error("emrDocument.HEADER_URL not null but steam null:" + emrDocument.HEADER_URL);
                        }

                        var apiresult = ApiConsumerWrapperStore.EmrConsumerWrapper.Post<DocumentTDO>(true, "api/EmrDocument/CreateByTdo", param, tdo);
                        if (apiresult != null)
                        {
                            string sql = "UPDATE EMR_DOCUMENT SET DOCUMENT_CLOUD_ID = :param1 WHERE ID = :param2";
                            if (!EMR.DAO.Base.DAOWorker.SqlDAO.Execute(sql, apiresult.DocumentId, emrDocument.ID))
                            {
                                Inventec.Common.Logging.LogSystem.Error("cap nhat du lieu emr document that bai!");
                                Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => apiresult), apiresult));
                            }
                        }
                        else
                        {
                            Inventec.Common.Logging.LogSystem.Error("tao du lieu emr document that bai!");
                            Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => emrDocument), emrDocument));
                            Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param));
                        }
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
