using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetConfigBO;
using EMR.GetManager.GetConfigBO.EmrConfig.Ev;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.ConfigManager
{
    public class Loader
    {
        private static Object thisLock = new Object();

        private static List<EMR_CONFIG> CONFIGs = new List<EMR_CONFIG>();

        public static bool RefreshConfig()
        {
            bool result = false;
            try
            {
                List<EMR_CONFIG> data = new GetConfigBusiness().Get<List<EMR_CONFIG>>(new EmrConfigFilterQuery());
                lock (thisLock)
                {
                    CONFIGs = data;
                    result = true;
                    LogSystem.Info("Load du lieu cau hinh EmrConfig thanh cong.");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public static List<EMR_CONFIG> GetConfig(string code, long branchId)
        {
            List<EMR_CONFIG> result = null;
            try
            {
                result = CONFIGs
                    .Where(o => o.KEY == code)
                    .ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        public static EMR_CONFIG GetConfig(string code)
        {
            EMR_CONFIG result = null;
            try
            {
                result = CONFIGs.Where(o => o.KEY == code).FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }
    }
}
