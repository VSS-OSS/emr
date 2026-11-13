using EMR.EFMODEL.DataModels;
using EMR.LibraryEventLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.EventLogUtil
{
    class EmrSignLog
    {
        internal static void Delete(EMR_DOCUMENT data, EMR_SIGN sign, EventLog.Enum logEnum)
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

                if (sign != null)
                {
                    string valuen = sign.NUM_ORDER.ToString();
                    string fieldNamen = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.SignOrder);
                    editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, fieldNamen, valuen));

                    if (!String.IsNullOrWhiteSpace(sign.LOGINNAME))
                    {
                        string value = string.Format("{0} - {1}", sign.LOGINNAME, sign.USERNAME);
                        string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.Signer);
                        editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, fieldName, value));
                    }

                    if (!String.IsNullOrWhiteSpace(sign.PATIENT_CODE))
                    {
                        string value = string.Format("{0} - {1}", sign.PATIENT_CODE, sign.VIR_PATIENT_NAME);
                        string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.PatientSign);
                        editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, fieldName, value));
                    }

                    if (sign.FLOW_ID.HasValue)
                    {
                        editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, "FLOW_ID", sign.UN_SIGNERS));
                    }
                }

                new EventLogGenerator(logEnum, String.Join(". ", editFields))
                    .TreatmentCode(data.TREATMENT_CODE)
                    .DocumentCode(data.DOCUMENT_CODE)
                    .Run();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        internal static void Edit(EMR_DOCUMENT data, List<EMR_SIGN> listOld, List<EMR_SIGN> listNew, EventLog.Enum logEnum)
        {
            try
            {
                if (data == null || listOld == null || listNew == null) return;

                List<string> editFields = new List<string>();

                listNew = listNew.OrderBy(o => o.NUM_ORDER).ToList();

                foreach (var item in listNew)
                {
                    string valuen = item.NUM_ORDER.ToString();
                    string fieldNamen = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.SignOrder);
                    editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, fieldNamen, valuen));

                    var old = listOld.FirstOrDefault(o => o.NUM_ORDER == item.NUM_ORDER);
                    if (old != null)
                    {
                        if (IsDiffString(item.LOGINNAME, old.LOGINNAME))
                        {
                            string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.Signer);
                            editFields.Add(String.Format(SimpleEventKey.FORMAT_EDIT, fieldName, old.USERNAME, item.USERNAME));
                        }

                        if (IsDiffString(item.PATIENT_CODE, old.PATIENT_CODE))
                        {
                            string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.PatientSign);
                            editFields.Add(String.Format(SimpleEventKey.FORMAT_EDIT, fieldName, old.PATIENT_CODE, item.PATIENT_CODE));
                        }

                        if (IsDiffLong(item.FLOW_ID, old.FLOW_ID))
                        {
                            string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.PatientSign);
                            editFields.Add(String.Format(SimpleEventKey.FORMAT_EDIT, fieldName, old.UN_SIGNERS, item.UN_SIGNERS));
                        }
                    }
                    else
                    {
                        if (!String.IsNullOrWhiteSpace(item.LOGINNAME))
                        {
                            string value = string.Format("{0} - {1}", item.LOGINNAME, item.USERNAME);
                            string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.Signer);
                            editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, fieldName, value));
                        }

                        if (!String.IsNullOrWhiteSpace(item.PATIENT_CODE))
                        {
                            string value = string.Format("{0} - {1}", item.PATIENT_CODE, item.VIR_PATIENT_NAME);
                            string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.PatientSign);
                            editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, fieldName, value));
                        }

                        if (item.FLOW_ID.HasValue)
                        {
                            editFields.Add(String.Format(SimpleEventKey.FORMAT_VALUE, "FLOW_ID", item.UN_SIGNERS));
                        }
                    }
                }

                new EventLogGenerator(logEnum, String.Join(". ", editFields))
                    .TreatmentCode(data.TREATMENT_CODE)
                    .DocumentCode(data.DOCUMENT_CODE)
                    .Run();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private static bool IsDiffString(string oldValue, string newValue)
        {
            return (oldValue ?? "") != (newValue ?? "");
        }

        private static bool IsDiffLong(long? oldValue, long? newValue)
        {
            return (oldValue ?? -1) != (newValue ?? -1);
        }
    }
}
