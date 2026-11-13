using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.LibraryMessage;

namespace EMR.UTILITY
{
    public static class MessageUtil
    {
        public static void SetMessage(CommonParam param, LibraryMessage.Message.Enum en, params string[] extraMessage)
        {
            try
            {
                string message = GetMessage(en);
                if (extraMessage != null && extraMessage.Length > 0)
                {
                    message = String.Format(message, extraMessage);
                }

                string messageCode = Enum.GetName(typeof(EMR.LibraryMessage.Message.Enum), en);

                AddMessage(param, message, messageCode);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        public static string GetMessage(LibraryMessage.Message.Enum en)
        {
            try
            {
                Message message = LibraryMessage.DatabaseMessage.Get(null, en);
                return message != null ? message.message : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        public static string GetMessage(LibraryMessage.Message.Enum en, params string[] extraMessage)
        {
            try
            {
                string message = GetMessage(en);
                if (extraMessage != null && extraMessage.Length > 0)
                {
                    message = String.Format(message, extraMessage);
                }
                return message;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }
        private static void AddMessage(CommonParam param, string message, string messageCode)
        {
            if (message != null)
            {
                if (!param.Messages.Contains(message))
                {
                    param.Messages.Add(message);
                }
            }

            if (messageCode != null)
            {
                if (!param.MessageCodes.Contains(messageCode))
                {
                    param.MessageCodes.Add(messageCode);
                }
            }
        }
    }
}
