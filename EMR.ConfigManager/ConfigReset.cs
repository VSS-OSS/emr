using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EMR.ConfigManager
{
    public class ConfigReset : BusinessBase
    {
        public ConfigReset()
            : base()
        {

        }

        public ConfigReset(CommonParam param)
            : base(param)
        {

        }

        public ApiResultObject<bool> ResetAll()
        {
            ApiResultObject<bool> result = null;
            try
            {
                var rsData = new ConfigReset(param).ResetConfig();
                if (rsData)
                {
                    LogSystem.Info("Tai lai cau hinh EMR thanh cong");
                }
                result = this.PackResult(rsData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
                param.HasException = true;
            }

            return result;
        }

        internal bool ResetConfig()
        {
            bool result = true;
            try
            {
                result = result && Loader.RefreshConfig();
                if (result)
                {
                    List<Type> cfgs = GetAllCFG();
                    if (cfgs != null && cfgs.Count > 0)
                    {
                        foreach (Type cfg in cfgs)
                        {
                            try
                            {
                                MethodInfo methodInfo = cfg.GetMethod("Reload");
                                if (methodInfo != null)
                                {
                                    methodInfo.Invoke(null, null);
                                }
                            }
                            catch (Exception ex)
                            {
                                LogSystem.Error(ex);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        private List<Type> GetAllCFG()
        {
            return Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.IsClass && !t.IsInterface
                    && !t.IsGenericTypeDefinition
                    && !t.IsAbstract
                    && t.Namespace == "EMR.ConfigManager"
                    && t.FullName.EndsWith("CFG"))
                .ToList();

        }

    }
}
