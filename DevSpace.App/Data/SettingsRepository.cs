using DevSpace.App.Models;
using DevSpace.App.Utils;
using System;
using System.IO;
using System.Text.Json;

namespace DevSpace.App.Data
{
    /// <summary>
    /// Handles reading and writing AppSettings to disk.
    /// Settings are stored in AppData\Roaming\DevSpace\settings.json
    /// </summary>
    public class SettingsRepository
    {
        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "DevSpace");

        private static readonly string FilePath = Path.Combine(FolderPath, "settings.json");

        public AppSettings Load()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new AppSettings();

                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to load settings", ex);
                return new AppSettings();
            }
        }

        public void Save(AppSettings settings)
        {
            try
            {
                Directory.CreateDirectory(FolderPath);
                string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
                Logger.Info("Settings saved");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to save settings", ex);
            }
        }
    }
}