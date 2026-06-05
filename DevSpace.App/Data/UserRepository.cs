using DevSpace.App.Models;
using DevSpace.App.Utils;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace DevSpace.App.Data
{
    /// <summary>
    /// Handles reading and writing User profiles to disk.
    /// All users stored in AppData\Roaming\DevSpace\users.json
    /// </summary>
    public class UserRepository
    {
        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DevSpace");
        private static readonly string FilePath = Path.Combine(FolderPath, "users.json");

        public List<User> GetAll()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new List<User>();

                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to load users", ex);
                return new List<User>();
            }
        }
        public User? GetById(Guid id)
        {
            return GetAll().FirstOrDefault(u => u.Id == id);
        }

        public User? GetByUsername(string username)
        {
            return GetAll().FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public void Save(User user)
        {
            try
            {
                var users = GetAll();
                int index = users.FindIndex(u => u.Id == user.Id);
                if (index >= 0)
                    users[index] = user;
                else
                    users.Add(user);
                Directory.CreateDirectory(FolderPath);
                string json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
                Logger.Info("User saved");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to save user", ex);
            }
        }

        public bool Exists(string username)
        {
            return GetAll().Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

    }
}
