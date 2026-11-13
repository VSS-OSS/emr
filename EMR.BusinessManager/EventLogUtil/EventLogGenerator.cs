using EMR.LibraryEventLog;
using Inventec.Common.Logging;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.EventLogUtil
{
    class EventLogGenerator
    {
        private EventLog.Enum logEnum;
        private object[] extraParams;

        public EventLogGenerator(EventLog.Enum en, params object[] extras)
        {
            this.logEnum = en;
            this.extraParams = extras;
        }

        [SimpleEventKey(SimpleEventKey.PATIENT_CODE)]
        private string patientCode;
        public EventLogGenerator PatientCode(string p)
        {
            this.patientCode = p;
            return this;
        }

        [SimpleEventKey(SimpleEventKey.TREATMENT_CODE)]
        private string treatmentCode;
        public EventLogGenerator TreatmentCode(string p)
        {
            this.treatmentCode = p;
            return this;
        }

        [SimpleEventKey(SimpleEventKey.DOCUMENT_CODE)]
        private string documentCode;
        public EventLogGenerator DocumentCode(string p)
        {
            this.documentCode = p;
            return this;
        }

        [SimpleEventKey(SimpleEventKey.HIS_CODE)]
        private string hisCode;
        public EventLogGenerator HisCode(string p)
        {
            this.hisCode = p;
            return this;
        }

        public void Run()
        {
            try
            {
                string logContent = LogCommonUtil.GetEventLogContent(this.logEnum);

                if (!string.IsNullOrWhiteSpace(logContent))
                {
                    if (this.extraParams != null && this.extraParams.Length > 0)
                    {
                        logContent = String.Format(logContent, extraParams);
                    }

                    FieldInfo[] fields = typeof(EventLogGenerator).GetFields(BindingFlags.NonPublic | BindingFlags.Instance);
                    foreach (FieldInfo field in fields)
                    {
                        if (field.CustomAttributes != null && field.CustomAttributes.Count() > 0)
                        {
                            SimpleEventKey simpleEventKey = (SimpleEventKey)field.GetCustomAttribute(typeof(SimpleEventKey), false);
                            ComplexEventKey complexEventKey = (ComplexEventKey)field.GetCustomAttribute(typeof(ComplexEventKey), false);

                            string val = "";

                            if (field.FieldType.IsGenericType && field.FieldType.GetGenericTypeDefinition() == typeof(List<>))
                            {
                                IEnumerable list = (IEnumerable)field.GetValue(this);
                                if (list != null)
                                {
                                    foreach (var t in list)
                                    {
                                        if (t != null)
                                        {
                                            val += string.IsNullOrWhiteSpace(val) ? t.ToString() : "; " + t.ToString();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                val = field.GetValue(this) != null ? field.GetValue(this).ToString() : "";
                            }

                            if (simpleEventKey != null)
                            {
                                val = !string.IsNullOrWhiteSpace(val) ? string.Format("{0}: {1}", simpleEventKey.Value, val) : val;
                                logContent = logContent.Replace("%" + simpleEventKey.Value + "%", val);
                            }
                            if (complexEventKey != null)
                            {
                                logContent = logContent.Replace("%" + complexEventKey.Value + "%", val);
                            }
                        }
                    }

                    EventLogCache.Push(logContent);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        public void Run(string loginname)
        {
            try
            {
                string logContent = LogCommonUtil.GetEventLogContent(this.logEnum);

                if (!string.IsNullOrWhiteSpace(logContent))
                {
                    if (this.extraParams != null && this.extraParams.Length > 0)
                    {
                        logContent = String.Format(logContent, extraParams);
                    }

                    FieldInfo[] fields = typeof(EventLogGenerator).GetFields(BindingFlags.NonPublic | BindingFlags.Instance);
                    foreach (FieldInfo field in fields)
                    {
                        if (field.CustomAttributes != null && field.CustomAttributes.Count() > 0)
                        {
                            SimpleEventKey simpleEventKey = (SimpleEventKey)field.GetCustomAttribute(typeof(SimpleEventKey), false);
                            ComplexEventKey complexEventKey = (ComplexEventKey)field.GetCustomAttribute(typeof(ComplexEventKey), false);

                            string val = "";

                            if (field.FieldType.IsGenericType && field.FieldType.GetGenericTypeDefinition() == typeof(List<>))
                            {
                                IEnumerable list = (IEnumerable)field.GetValue(this);
                                if (list != null)
                                {
                                    foreach (var t in list)
                                    {
                                        if (t != null)
                                        {
                                            val += string.IsNullOrWhiteSpace(val) ? t.ToString() : "; " + t.ToString();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                val = field.GetValue(this) != null ? field.GetValue(this).ToString() : "";
                            }

                            if (simpleEventKey != null)
                            {
                                val = !string.IsNullOrWhiteSpace(val) ? string.Format("{0}: {1}", simpleEventKey.Value, val) : val;
                                logContent = logContent.Replace("%" + simpleEventKey.Value + "%", val);
                            }
                            if (complexEventKey != null)
                            {
                                logContent = logContent.Replace("%" + complexEventKey.Value + "%", val);
                            }
                        }
                    }

                    EventLogCache.Push(logContent, loginname);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
