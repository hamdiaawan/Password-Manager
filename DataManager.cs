using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace PasswordManager
{
    // Handles all file operations for storing password data
    public class DataManager
    {
        private readonly string _dataFolder;
        private readonly string _dataFile;
        private readonly string _masterFile;

        public DataManager()
        {
            // Store data in AppData folder so it persists between sessions
            _dataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MyPasswordManager"
            );
            _dataFile = Path.Combine(_dataFolder, "passwords.json");
            _masterFile = Path.Combine(_dataFolder, "master.dat");

            // Create folder if it doesn't exist
            if (!Directory.Exists(_dataFolder))
                Directory.CreateDirectory(_dataFolder);
        }

        // Checks if a master password has been set before
        public bool MasterPasswordExists()
        {
            return File.Exists(_masterFile);
        }

        // Saves the master password hash to disk
        public void SaveMasterPasswordHash(string hash)
        {
            File.WriteAllText(_masterFile, hash);
        }

        // Loads the stored master password hash
        public string LoadMasterPasswordHash()
        {
            if (!File.Exists(_masterFile))
                return null;
            return File.ReadAllText(_masterFile);
        }

        // Saves all password entries to disk as JSON
        public bool SaveEntries(List<PasswordEntry> entries)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(entries, options);
                File.WriteAllText(_dataFile, json);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving data: {ex.Message}", "Save Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Loads all password entries from disk
        public List<PasswordEntry> LoadEntries()
        {
            try
            {
                if (!File.Exists(_dataFile))
                    return new List<PasswordEntry>();

                string json = File.ReadAllText(_dataFile);
                return JsonSerializer.Deserialize<List<PasswordEntry>>(json)
                       ?? new List<PasswordEntry>();
            }
            catch
            {
                return new List<PasswordEntry>();
            }
        }

        // Returns path to data file (useful for showing user where data is stored)
        public string GetDataFilePath()
        {
            return _dataFile;
        }
    }
}
