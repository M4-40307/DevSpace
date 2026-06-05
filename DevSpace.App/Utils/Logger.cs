using System;
using System.Collections.Generic;
using System.Text;

using System;
using System.IO;

namespace DevSpace.App.Utils
{
    /// <summary>
    /// Static logger that writes timestamped entries to devspace.log.
    /// </summary>
    public static class Logger
    {
        private static readonly string LogPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "DevSpace", "devspace.log");

        public static void Info(string message) => Write("INFO", message);
        public static void Warning(string message) => Write("WARNING", message);
        public static void Error(string message, Exception? ex = null)
        {
            Write("ERROR", message);
            if (ex != null) Write("ERROR", ex.ToString());
        }

        private static void Write(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!);
                File.AppendAllText(LogPath,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}{Environment.NewLine}");
            }
            catch { /* to prevent the app from crashing */ }
        }
    }
}
