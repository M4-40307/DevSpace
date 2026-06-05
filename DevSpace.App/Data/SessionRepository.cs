using DevSpace.App.Models;
using DevSpace.App.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DevSpace.App.Data
{
    /// <summary>
    /// Handles reading and writing Sessions to disk.
    /// All sessions stored in AppData\Roaming\DevSpace\sessions.json
    /// </summary>
    public class SessionRepository
    {
        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "DevSpace");

        private static readonly string FilePath = Path.Combine(FolderPath, "sessions.json");

        public List<Session> GetAll()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new List<Session>();

                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<List<Session>>(json) ?? new List<Session>();
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to load sessions", ex);
                return new List<Session>();
            }
        }

        public Session? GetById(Guid id)
        {
            return GetAll().FirstOrDefault(s => s.Id == id);
        }

        public void Save(Session session)
        {
            try
            {
                var sessions = GetAll();
                int index = sessions.FindIndex(s => s.Id == session.Id);
                if (index >= 0)
                    sessions[index] = session;
                else
                    sessions.Add(session);

                Directory.CreateDirectory(FolderPath);
                string json = JsonSerializer.Serialize(sessions, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
                Logger.Info("Session saved");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to save session", ex);
            }
        }

        public void Delete(Guid id)
        {
            try
            {
                var sessions = GetAll();
                sessions.RemoveAll(s => s.Id == id);
                string json = JsonSerializer.Serialize(sessions, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
                Logger.Info($"Session {id} deleted");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to delete session", ex);
            }
        }
    }
}