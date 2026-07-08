using System;
using System.Text;

namespace PasswordManager
{
    // Generates strong random passwords
    public static class PasswordGenerator
    {
        private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
        private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Digits = "0123456789";
        private const string Symbols = "!@#$%^&*()_+-=[]{}|;:,.<>?";

        private static readonly Random _random = new Random();

        public static string Generate(int length = 16, bool useLower = true,
            bool useUpper = true, bool useDigits = true, bool useSymbols = true)
        {
            // Build the character pool based on selected options
            string charPool = "";
            if (useLower) charPool += Lowercase;
            if (useUpper) charPool += Uppercase;
            if (useDigits) charPool += Digits;
            if (useSymbols) charPool += Symbols;

            if (string.IsNullOrEmpty(charPool))
                charPool = Lowercase + Uppercase + Digits; // fallback

            StringBuilder password = new StringBuilder();

            // Make sure at least one character from each selected category is included
            if (useLower) password.Append(Lowercase[_random.Next(Lowercase.Length)]);
            if (useUpper) password.Append(Uppercase[_random.Next(Uppercase.Length)]);
            if (useDigits) password.Append(Digits[_random.Next(Digits.Length)]);
            if (useSymbols) password.Append(Symbols[_random.Next(Symbols.Length)]);

            // Fill the rest randomly
            for (int i = password.Length; i < length; i++)
            {
                password.Append(charPool[_random.Next(charPool.Length)]);
            }

            // Shuffle to avoid predictable pattern at the start
            return Shuffle(password.ToString());
        }

        private static string Shuffle(string input)
        {
            char[] chars = input.ToCharArray();
            for (int i = chars.Length - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                char temp = chars[i];
                chars[i] = chars[j];
                chars[j] = temp;
            }
            return new string(chars);
        }

        // Checks how strong a password is (0-100 score)
        public static int GetStrengthScore(string password)
        {
            if (string.IsNullOrEmpty(password)) return 0;

            int score = 0;

            // Length scoring
            if (password.Length >= 8) score += 20;
            if (password.Length >= 12) score += 10;
            if (password.Length >= 16) score += 10;

            // Character variety scoring
            bool hasLower = false, hasUpper = false, hasDigit = false, hasSymbol = false;
            foreach (char c in password)
            {
                if (char.IsLower(c)) hasLower = true;
                else if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else hasSymbol = true;
            }

            if (hasLower) score += 15;
            if (hasUpper) score += 15;
            if (hasDigit) score += 15;
            if (hasSymbol) score += 15;

            return Math.Min(score, 100);
        }

        public static string GetStrengthLabel(int score)
        {
            if (score < 30) return "Weak";
            if (score < 60) return "Fair";
            if (score < 80) return "Good";
            return "Strong";
        }
    }
}
