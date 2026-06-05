using System;
using System.Security.Cryptography;
using System.Text;

namespace DevSpace.App.Utils
{
    /// <summary>
    /// Utility class for hashing and verifying passwords.
    /// </summary>
    public static class PasswordHelper
    {
        public static string Hash(string password)
        {
            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        public static bool Verify(string password, string hash)
        {
            return Hash(password) == hash;
        }
    }
}