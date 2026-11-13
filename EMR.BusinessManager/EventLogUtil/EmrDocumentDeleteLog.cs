using EMR.EFMODEL.DataModels;
using EMR.LibraryEventLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.EventLogUtil
{
    class EmrDocumentDeleteLog
    {
        internal static void Run(V_EMR_DOCUMENT data, EventLog.Enum logEnum)
        {
            try
            {
                if (data == null) return;

                List<string> editFields = new List<string>();

                if (!String.IsNullOrWhiteSpace(data.DOCUMENT_NAME))
                {
                    string value = data.DOCUMENT_NAME;
                    string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.DocumentName);
                    editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, fieldName, value));
                }

                if (data.DOCUMENT_TYPE_ID.HasValue)
                {
                    string value = data.DOCUMENT_TYPE_NAME;
                    string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.DocumentTypeName);
                    editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, fieldName, value));
                }

                if (data.DOCUMENT_GROUP_ID.HasValue)
                {
                    string value = data.DOCUMENT_GROUP_NAME;
                    string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.DocumentGroupName);
                    editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, fieldName, value));
                }

                if (!String.IsNullOrWhiteSpace(data.HIS_ORDER))
                {
                    string value = data.HIS_ORDER;
                    string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.HisOrder);
                    editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, fieldName, value));
                }

                if (!String.IsNullOrWhiteSpace(data.UN_SIGNERS))
                {
                    string value = data.UN_SIGNERS;
                    string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.UnSigners);
                    editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, fieldName, value));
                }

                if (!String.IsNullOrWhiteSpace(data.SIGNERS))
                {
                    string value = data.SIGNERS;
                    string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.Signers);
                    editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, fieldName, value));
                }

                if (!String.IsNullOrWhiteSpace(data.CANCEL_LOGINNAME))
                {
                    string value = data.CANCEL_LOGINNAME + "-" + data.CANCEL_USERNAME;
                    string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.CancelLoginname);
                    editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, fieldName, value));
                }

                new EventLogGenerator(logEnum, String.Join(". ", editFields))
                    .TreatmentCode(data.TREATMENT_CODE)
                    .DocumentCode(data.DOCUMENT_CODE)
                    .HisCode(data.HIS_CODE)
                    .Run();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
