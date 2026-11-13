using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace EMR.Firebase
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            log4net.Config.XmlConfigurator.Configure();

            try
            {

                string cmdLn = "";

                for (var i = 0; i < args.Length; i++)
                {
                    cmdLn += args[i];
                }

                string[] tmpCmd = cmdLn.Split('|');
                string messageBase64 = "";

                for (int i = 0; i < tmpCmd.Count(); i++)
                {
                    if (tmpCmd[i] == "msg") messageBase64 = tmpCmd[i + 1];
                    i++;
                }

                LogSystem.Info("messageBase64: " + messageBase64);

                string message = "";
                //string message = "{\"message\":{\"token\":\"eq-N0Yd-v0YGmtki8VNyQS:APA91bFPRPeVKN5B3k2IOp4toWhd4kvNXnDuFlu34llgA3QMJhzfAeOWMXAdz5exudttSBdzNlvzgmasYf7kY3-zSFhiG_osmIITBtGEWkIKAXCwsc_24vly9XLycs1ROxhR6W_Soecn\",\"notification\":{\"title\":\"Bệnh án điện tử\",\"body\":\"Văn bản TRÌNH KÝ\\nDao Duc Ninh đã trình ký văn bản \\\"In thẻ bệnh nhân\\\"\"},\"data\":{\"DocumentId\":\"6416196\",\"Username\":\"Dao Duc Ninh\",\"NotifyType\":\"1\",\"DocumentTypeName\":\"Thẻ bệnh nhân\"}}}";
                if (!String.IsNullOrWhiteSpace(messageBase64))
                {
                    message = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(messageBase64));
                }

                if (!String.IsNullOrWhiteSpace(message))
                {
                    LogSystem.Info("msg: " + message);

                    Processor.SendMessageAsync(message).Wait(30000);
                }

                LogSystem.Info("Exit!");

                //Console.ReadLine();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
