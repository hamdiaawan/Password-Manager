using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PasswordManager
{
    // This class handles all encryption and decryption using AES algorithm
    public static class EncryptionHelper
    {
        // We use a fixed salt for key derivation (in real-world, store this securely)
        private static readonly byte[] Salt = Encoding.UTF8.GetBytes("PM_Salt_2024_AP");

        // Derives a 256-bit key from the master password
        private static byte[] DeriveKey(string masterPassword)
        {
            using (var deriveBytes = new Rfc2898DeriveBytes(masterPassword, Salt, 10000))
            {
                return deriveBytes.GetBytes(32); // 256 bits
            }
        }

        // Encrypts plain text using AES
        public static string Encrypt(string plainText, string masterPassword)
        {
            byte[] key = DeriveKey(masterPassword);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.GenerateIV();

                using (var encryptor = aes.CreateEncryptor())
                using (var ms = new MemoryStream())
                {
                    // Write IV at the beginning so we can read it during decryption
                    ms.Write(aes.IV, 0, aes.IV.Length);

                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    using (var writer = new StreamWriter(cs))
                    {
                        writer.Write(plainText);
                    }

                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        // Decrypts cipher text using AES
        public static string Decrypt(string cipherText, string masterPassword)
        {
            try
            {
                byte[] key = DeriveKey(masterPassword);
                byte[] fullCipher = Convert.FromBase64String(cipherText);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = key;

                    // Extract IV from the beginning of the cipher
                    byte[] iv = new byte[aes.BlockSize / 8];
                    Array.Copy(fullCipher, 0, iv, 0, iv.Length);
                    aes.IV = iv;

                    byte[] cipherBytes = new byte[fullCipher.Length - iv.Length];
                    Array.Copy(fullCipher, iv.Length, cipherBytes, 0, cipherBytes.Length);

                    using (var decryptor = aes.CreateDecryptor())
                    using (var ms = new MemoryStream(cipherBytes))
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    using (var reader = new StreamReader(cs))
                    {
                        return reader.ReadToEnd();
                    }
                }
            }
            catch
            {
                return null; // Returns null if decryption fails (wrong master password)
            }
        }

        // Hashes the master password for verification
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "MasterSalt_PM"));
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}
