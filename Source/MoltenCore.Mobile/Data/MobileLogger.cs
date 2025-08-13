using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MoltenCore.Mobile.Data
{
    public static class MobileLogger
    {
        static readonly object _locker = new object();
        static string Path;
        public static void Log(string logMessage)
        {            
            try
            {
                Path = Xamarin.Essentials.FileSystem.AppDataDirectory + "//debug.log";
                // Trace.WriteLine(logMessage);
                WriteToLog(logMessage);
            }
            catch (Exception e)
            {
                
            }
        }

        public static string ReadLog()
        {
            lock (_locker)
            {
                return File.ReadAllText(Path);
            }
        }

        public static void ClearLog()
        {
            lock (_locker)
            {
                File.Delete(Path);
            }
        }

        static void WriteToLog(string logMessage)
        {
            lock (_locker)
            {
                var log = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss > ") + logMessage;
                System.Diagnostics.Debug.WriteLine("<<< [MoltenCore] >>>|" + log);
                File.AppendAllText(Path, log + Environment.NewLine + "-------------------------------------------------------------" + Environment.NewLine);
            }
        }
    }
}
