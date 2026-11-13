using EMR.BusinessManager.DocumentBO;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrAttachment.Ev;
using EMR.GetManager.GetDocumentBO.EmrDocument.Ev;
using EMR.GetManager.GetDocumentBO.EmrVersion.Ev;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EMR.BusinessManager.Processor
{
    class DeleteOldVersionProcessor : BusinessBase
    {
        public DeleteOldVersionProcessor()
        {
        }

        public DeleteOldVersionProcessor(CommonParam param)
            : base(param)
        {
        }

        internal void Run(List<EMR_VERSION> data)
        {
            Thread DeleteVersion = new Thread(DeteleOldData);
            try
            {
                DeleteVersion.Start(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        internal void Run(List<EMR_DOCUMENT> data)
        {
            Thread DeleteDocument = new Thread(DeteleDocumentData);
            try
            {
                DeleteDocument.Start(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void DeteleDocumentData(object obj)
        {
            Inventec.Common.Logging.LogSystem.Info("begin DeteleDocumentData");
            try
            {
                if (IsNotNull(obj))
                {
                    List<EMR_DOCUMENT> dataDocument = obj as List<EMR_DOCUMENT>;

                    Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => dataDocument), dataDocument));
                    //chờ 1 phút sau thì mới xóa file
                    //tránh rollback dữ liệu
                    Thread.Sleep(60000);
                    List<EMR_VERSION> listVersion = new List<EMR_VERSION>();
                    List<EMR_ATTACHMENT> listAttachment = new List<EMR_ATTACHMENT>();

                    List<long> documentIds = dataDocument.Select(s => s.ID).Distinct().ToList();
                    EmrDocumentFilterQuery docFilter = new EmrDocumentFilterQuery();
                    docFilter.IDs = documentIds;
                    List<EMR_DOCUMENT> allDocument = new GetDocumentBusiness().Get<List<EMR_DOCUMENT>>(docFilter);

                    int skip = 0;
                    while (documentIds.Count - skip > 0)
                    {
                        List<long> listIds = documentIds.Skip(skip).Take(100).ToList();
                        skip += 100;

                        EmrVersionFilterQuery verFilter = new EmrVersionFilterQuery();
                        verFilter.DOCUMENT_IDs = listIds;
                        List<EMR_VERSION> allVersion = new GetDocumentBusiness().Get<List<EMR_VERSION>>(verFilter);
                        if (IsNotNullOrEmpty(allVersion))
                        {
                            listVersion.AddRange(allVersion);
                        }

                        EmrAttachmentFilterQuery attFilter = new EmrAttachmentFilterQuery();
                        attFilter.DOCUMENT_IDs = listIds;
                        List<EMR_ATTACHMENT> allAttach = new GetDocumentBusiness().Get<List<EMR_ATTACHMENT>>(attFilter);
                        if (IsNotNullOrEmpty(allAttach))
                        {
                            listAttachment.AddRange(allAttach);
                        }
                    }

                    //tồn tại dữ liệu thì mới xóa
                    if (IsNotNullOrEmpty(listVersion))
                    {
                        List<EMR_VERSION> toDelete = new List<EMR_VERSION>();

                        var groupByDocument = listVersion.GroupBy(o => o.DOCUMENT_ID).ToList();
                        foreach (var grDoc in groupByDocument)
                        {
                            foreach (var item in grDoc)
                            {
                                EMR_DOCUMENT doc = allDocument.Where(o => o.ID == item.DOCUMENT_ID).First();
                                if (!String.IsNullOrEmpty(doc.CANCELER))
                                {
                                    var canceler = doc.CANCELER;
                                    if (!String.IsNullOrWhiteSpace(item.URL) && item.URL.Contains(canceler + "."))
                                    {
                                        item.URL = item.URL.Remove(item.URL.LastIndexOf(canceler + "."), canceler.Length);
                                    }
                                    if (!String.IsNullOrWhiteSpace(item.JSON_URL) && item.JSON_URL.Contains(canceler + "."))
                                    {
                                        item.JSON_URL = item.JSON_URL.Remove(item.JSON_URL.LastIndexOf(canceler + "."), canceler.Length);
                                    }
                                    if (!String.IsNullOrWhiteSpace(item.XML_URL) && item.XML_URL.Contains(canceler + "."))
                                    {
                                        item.XML_URL = item.XML_URL.Remove(item.XML_URL.LastIndexOf(canceler + "."), canceler.Length);
                                    }
                                }

                                try
                                {
                                    if (Inventec.Fss.Client.FileDelete.DeleteFile(Constant.APPLICATION_CODE, item.URL))
                                    {
                                        toDelete.Add(item);
                                    }
                                }
                                catch (Inventec.Fss.Client.FileDeleteException ex)
                                {
                                    Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("__FileDeleteException__", ex));
                                }

                                if (!String.IsNullOrWhiteSpace(item.JSON_URL))
                                {
                                    try
                                    {
                                        Inventec.Fss.Client.FileDelete.DeleteFile(Constant.APPLICATION_CODE, item.JSON_URL);
                                    }
                                    catch (Inventec.Fss.Client.FileDeleteException ex)
                                    {
                                        Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("__FileDeleteException__", ex));
                                    }
                                }

                                if (!String.IsNullOrWhiteSpace(item.XML_URL))
                                {
                                    try
                                    {
                                        Inventec.Fss.Client.FileDelete.DeleteFile(Constant.APPLICATION_CODE, item.XML_URL);
                                    }
                                    catch (Inventec.Fss.Client.FileDeleteException ex)
                                    {
                                        Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("__FileDeleteException__", ex));
                                    }
                                }
                            }
                        }

                        if (IsNotNullOrEmpty(toDelete))
                        {
                            CommonParam param = new CommonParam();
                            if (!new DocumentBusinessObject(param).Delete<List<EMR_VERSION>>(toDelete))
                            {
                                Inventec.Common.Logging.LogSystem.Error("Xóa EMR_VERSION thất bại." + Inventec.Common.Logging.LogUtil.TraceData("__toDelete__", toDelete) + Inventec.Common.Logging.LogUtil.TraceData("__param__", param));
                            }
                        }
                    }

                    if (IsNotNullOrEmpty(listAttachment))
                    {
                        foreach (var attachment in listAttachment)
                        {
                            if (!String.IsNullOrWhiteSpace(attachment.URL))
                            {
                                try
                                {
                                    Inventec.Fss.Client.FileDelete.DeleteFile(Constant.APPLICATION_CODE, attachment.URL);
                                }
                                catch (Inventec.Fss.Client.FileDeleteException ex)
                                {
                                    Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("__FileDeleteException__", ex));
                                    Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => attachment), attachment));
                                }
                            }
                        }

                        CommonParam param = new CommonParam();
                        if (!new DocumentBusinessObject(param).Delete<List<EMR_ATTACHMENT>>(listAttachment))
                        {
                            Inventec.Common.Logging.LogSystem.Error("Xóa EMR_ATTACHMENT thất bại." + Inventec.Common.Logging.LogUtil.TraceData("__toDelete__", listAttachment) + Inventec.Common.Logging.LogUtil.TraceData("__param__", param));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void DeteleOldData(object obj)
        {
            Inventec.Common.Logging.LogSystem.Info("begin DeteleOldData");
            try
            {
                if (IsNotNull(obj))
                {
                    List<EMR_VERSION> newVersions = obj as List<EMR_VERSION>;

                    Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => newVersions), newVersions));
                    //chờ 1 phút sau thì mới xóa file
                    //tránh rollback dữ liệu
                    Thread.Sleep(60000);
                    List<EMR_VERSION> listVersion = new List<EMR_VERSION>();

                    List<long> documentIds = newVersions.Select(s => s.DOCUMENT_ID).Distinct().ToList();
                    EmrDocumentFilterQuery docFilter = new EmrDocumentFilterQuery();
                    docFilter.IDs = documentIds;
                    List<EMR_DOCUMENT> allDocument = new GetDocumentBusiness().Get<List<EMR_DOCUMENT>>(docFilter);

                    int skip = 0;
                    while (documentIds.Count - skip > 0)
                    {
                        List<long> listIds = documentIds.Skip(skip).Take(100).ToList();
                        skip += 100;

                        EmrVersionFilterQuery verFilter = new EmrVersionFilterQuery();
                        verFilter.DOCUMENT_IDs = listIds;
                        List<EMR_VERSION> allVersion = new GetDocumentBusiness().Get<List<EMR_VERSION>>(verFilter);
                        if (IsNotNullOrEmpty(allVersion))
                        {
                            listVersion.AddRange(allVersion);
                        }
                    }

                    //tồn tại dữ liệu thì mới xóa
                    if (IsNotNullOrEmpty(listVersion))
                    {
                        List<EMR_VERSION> toDelete = new List<EMR_VERSION>();

                        //kiểm tra số lượng version có khớp với số lượng tạo mới không.
                        List<EMR_VERSION> listCheck = listVersion.Where(o => newVersions.Exists(e => e.ID == o.ID)).ToList();
                        if (IsNotNullOrEmpty(listCheck) && listCheck.Count == newVersions.Count)
                        {
                            listVersion = listVersion.OrderBy(o => o.ID).ToList();

                            var groupByDocument = listVersion.GroupBy(o => o.DOCUMENT_ID).ToList();
                            foreach (var grDoc in groupByDocument)
                            {
                                //chỉ xóa các version tạo trước. không xóa version tạo sau
                                long MaxId = newVersions.Where(o => o.DOCUMENT_ID == grDoc.Key).Max(o => o.ID);

                                foreach (var item in grDoc)
                                {
                                    if (MaxId <= item.ID)
                                    {
                                        break;
                                    }

                                    if (newVersions.Exists(e => e.ID == item.ID))
                                    {
                                        continue;
                                    }
                                    EMR_DOCUMENT doc = allDocument.Where(o => o.ID == item.DOCUMENT_ID).First();
                                    if (!String.IsNullOrEmpty(doc.CANCELER))
                                    {
                                        var canceler = doc.CANCELER;
                                        if (!String.IsNullOrWhiteSpace(item.URL) && item.URL.Contains(canceler + "."))
                                        {
                                            item.URL = item.URL.Remove(item.URL.LastIndexOf(canceler + "."), canceler.Length);
                                        }
                                        if (!String.IsNullOrWhiteSpace(item.JSON_URL) && item.JSON_URL.Contains(canceler + "."))
                                        {
                                            item.JSON_URL = item.JSON_URL.Remove(item.JSON_URL.LastIndexOf(canceler + "."), canceler.Length);
                                        }
                                        if (!String.IsNullOrWhiteSpace(item.XML_URL) && item.XML_URL.Contains(canceler + "."))
                                        {
                                            item.XML_URL = item.XML_URL.Remove(item.XML_URL.LastIndexOf(canceler + "."), canceler.Length);
                                        }
                                    }

                                    try
                                    {
                                        if (Inventec.Fss.Client.FileDelete.DeleteFile(Constant.APPLICATION_CODE, item.URL))
                                        {
                                            toDelete.Add(item);
                                        }
                                    }
                                    catch (Inventec.Fss.Client.FileDeleteException ex)
                                    {
                                        Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("__FileDeleteException__", ex));
                                    }

                                    if (!String.IsNullOrWhiteSpace(item.JSON_URL))
                                    {
                                        try
                                        {
                                            Inventec.Fss.Client.FileDelete.DeleteFile(Constant.APPLICATION_CODE, item.JSON_URL);
                                        }
                                        catch (Inventec.Fss.Client.FileDeleteException ex)
                                        {
                                            Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("__FileDeleteException__", ex));
                                        }
                                    }

                                    if (!String.IsNullOrWhiteSpace(item.XML_URL))
                                    {
                                        try
                                        {
                                            Inventec.Fss.Client.FileDelete.DeleteFile(Constant.APPLICATION_CODE, item.XML_URL);
                                        }
                                        catch (Inventec.Fss.Client.FileDeleteException ex)
                                        {
                                            Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("__FileDeleteException__", ex));
                                        }
                                    }
                                }
                            }
                        }

                        if (IsNotNullOrEmpty(toDelete))
                        {
                            CommonParam param = new CommonParam();
                            if (!new DocumentBusinessObject(param).Delete<List<EMR_VERSION>>(toDelete))
                            {
                                Inventec.Common.Logging.LogSystem.Error("Xóa EMR_VERSION thất bại." + Inventec.Common.Logging.LogUtil.TraceData("__toDelete__", toDelete) + Inventec.Common.Logging.LogUtil.TraceData("__param__", param));
                            }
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
