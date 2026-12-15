using EMR.BusinessManager.StorageMigrate;
using EMR.SDO;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.BusinessManager.Manager
{
    /// <summary>
    /// Chuyen file EMR tu o dia FSS sang MongoDB (GridFS). Xem StorageMigrateProcessor.
    /// </summary>
    public partial class EmrStorageMigrateManager : ManagerBase
    {
        public EmrStorageMigrateManager(CommonParam param)
            : base(param)
        {
        }

        /// <summary>Chay thu: khong ghi gi.</summary>
        public object Check(object data)
        {
            return this.Execute(data, "Check");
        }

        /// <summary>Chep file sang GridFS, doi soat qua FSS va doi URL.</summary>
        public object Migrate(object data)
        {
            return this.Execute(data, "Migrate");
        }

        /// <summary>Doi URL ve duong dan cu.</summary>
        public object Rollback(object data)
        {
            return this.Execute(data, "Rollback");
        }

        private object Execute(object data, string action)
        {
            List<EmrStorageMigrateResultSDO> result = null;
            try
            {
                EmrStorageMigrateSDO sdo = data as EmrStorageMigrateSDO;
                if (sdo == null)
                {
                    param.Messages.Add("Du lieu dau vao khong hop le.");
                    return null;
                }

                StorageMigrateProcessor processor = new StorageMigrateProcessor(param);
                switch (action)
                {
                    case "Check":
                        result = processor.Check(sdo);
                        break;
                    case "Migrate":
                        result = processor.Migrate(sdo);
                        break;
                    case "Rollback":
                        result = processor.Rollback(sdo);
                        break;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
