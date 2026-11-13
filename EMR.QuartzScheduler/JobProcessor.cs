using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.QuartzScheduler
{
    public class JobProcessor
    {
        private static bool isAdd = false;
        public static bool AddJob()
        {
            try
            {
                if (!isAdd)
                {
                    Config.LoadConfigTrigger.AddJob();
                    Resign.ResignDocumentTrigger.AddJob();
                    EventLog.ScanTrigger.AddJob();
                    License.LicenseTrigger.AddJob();
                    EmrDevice.EmrDeviceRemoveTrigger.AddJob();
                    EmrDocumentContent.SwapBlobToFileTrigger.AddJob();
                    EmrDocumentScaned.ScanDocumentTrigger.AddJob();
                    SyncCloud.SyncCloudTrigger.AddJob();
                    isAdd = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                isAdd = false;
            }
            return isAdd;
        }
    }
}
