using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.UTILITY
{
    public class FileUtil
    {
        public static string GenerateTempFileWithExtension(string extension)
        {
            try
            {
                string pathFolderTemp = GenerateTempFolderWithin();
                return Path.Combine(pathFolderTemp, Guid.NewGuid().ToString() + "." + extension);
            }
            catch (IOException exception)
            {
                Inventec.Common.Logging.LogSystem.Warn("Error create temp file: " + exception.Message);
                return "";
            }
        }

        public static string GenerateTempFileWithin()
        {
            try
            {
                string pathFolderTemp = GenerateTempFolderWithin();
                return Path.Combine(pathFolderTemp, Guid.NewGuid().ToString() + ".pdf");
            }
            catch (IOException exception)
            {
                Inventec.Common.Logging.LogSystem.Warn("Error create temp file: " + exception.Message);
                return "";
            }
        }

        public static string GenerateTempFolderWithin()
        {
            try
            {
                string pathFolderTemp = GenerateTempFolderWithinByDate();
                if (!Directory.Exists(pathFolderTemp))
                {
                    Directory.CreateDirectory(pathFolderTemp);
                }
                return pathFolderTemp;
            }
            catch (IOException exception)
            {
                Inventec.Common.Logging.LogSystem.Warn("Error create temp file: " + exception.Message);
                return "";
            }
        }

        public static string GenerateTempFolderWithinByDate()
        {
            try
            {
                string pathFolderTemp = Path.Combine(ParentTempFolder(), DateTime.Now.ToString("ddMMyyyy"));
                if (!Directory.Exists(pathFolderTemp))
                {
                    Directory.CreateDirectory(pathFolderTemp);
                }
                return pathFolderTemp;
            }
            catch (IOException exception)
            {
                Inventec.Common.Logging.LogSystem.Warn("Error create temp file: " + exception.Message);
                return "";
            }
        }

        public static string ParentTempFolder()
        {
            try
            {
                string pathFolderTemp = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "temp");
                return pathFolderTemp;
            }
            catch (IOException exception)
            {
                Inventec.Common.Logging.LogSystem.Warn("Error create temp file: " + exception.Message);
                return AppDomain.CurrentDomain.BaseDirectory;
            }
        }
    }
}
