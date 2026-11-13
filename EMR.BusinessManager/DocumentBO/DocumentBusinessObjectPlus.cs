using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO
{
    partial class DocumentBusinessObject : BusinessBase
    {
        internal bool CreateAndSign<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new CreateAndSign(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref  resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal bool SignPdf<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new SignPdf(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref  resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal bool Reject<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Reject(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref  resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal IExecute DeleteBehavior<T>(object data)
        {
            IExecute result = null;
            try
            {
                result = new Delete(param, data).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        internal bool Delete<T>(object data)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Delete(param, data).Execute<T>();
                result = behavior != null ? behavior.Run() : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal bool Finish<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Finish(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref  resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal bool UpdateSdo<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Update(param, data, null).Execute<T>();
                result = behavior != null ? behavior.Run(ref resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal bool MediRecordChecking<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Check(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal bool MakeDocumentMerge<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new MakeDocumentMerge(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal bool Issued<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Issued(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal bool Disissued<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Disissued(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal bool Cancel<T>(object data)
        {
            bool result = false;
            try
            {
                IExecute behavior = new Cancel(param, data).Execute<T>();
                result = behavior != null ? behavior.Run() : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal IExecute CancelBehavior<T>(object data)
        {
            IExecute result = null;
            try
            {
                result = new Cancel(param, data).Execute<T>();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        internal bool VerifySignData<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new VerifySignData(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref  resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal bool PatientSign<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new PatientSign(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref  resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }
        internal bool DeleteByCode<T>(object data)
        {
            bool result = false;
            try
            {
                IExecute behavior = new DeleteByCode(param, data).Execute<T>();
                result = behavior != null ? behavior.Run() : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal bool DownloadFile<T>(object data, ref object resultData)
        {
            bool result = false;
            try
            {
                IExecute behavior = new DownloadFile(param, data).Execute<T>();
                result = behavior != null ? behavior.Run(ref  resultData) : false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }
    }
}
