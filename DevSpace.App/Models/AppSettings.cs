using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace DevSpace.App.Models
{
    /// <summary>
    /// Stores user preferences and app configuration.
    /// Persisted to AppData on every change.
    /// </summary>
    public class AppSettings
    {
        public string WorkspaceRoot { get; set; } = "";
        public bool DarkMode { get; set; } = false;
        public int FontSize { get; set; } = 12;
        public DateTime LastLaunch { get; set; } = DateTime.UtcNow;
    }
}