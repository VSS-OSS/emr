using EMR.LibraryEventLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.EventLogUtil
{
    class LogCommonUtil
    {
        internal static string GetEventLogContent(EventLog.Enum logEnum)
        {
            EventLog eventLog = EMR.LibraryEventLog.DatabaseEventLog.Get("VI", logEnum);
            return eventLog != null ? eventLog.message : null;
        }
    }
}
