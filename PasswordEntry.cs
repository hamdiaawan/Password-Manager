using System;

namespace PasswordManager
{
    // Represents a single saved password entry
    public class PasswordEntry
    {
        public string Id { get; set; }
        public string Website { get; set; }
        public string Username { get; set; }
        public string EncryptedPassword { get; set; }
        public string Notes { get; set; }
        public DateTime DateAdded { get; set; }
        public DateTime LastModified { get; set; }

        public PasswordEntry()
        {
            Id = Guid.NewGuid().ToString();
            DateAdded = DateTime.Now;
            LastModified = DateTime.Now;
        }

        public PasswordEntry(string website, string username, string encryptedPassword, string notes = "")
        {
            Id = Guid.NewGuid().ToString();
            Website = website;
            Username = username;
            EncryptedPassword = encryptedPassword;
            Notes = notes;
            DateAdded = DateTime.Now;
            LastModified = DateTime.Now;
        }

        // For displaying in ListView
        public override string ToString()
        {
            return $"{Website} | {Username}";
        }
    }
}
