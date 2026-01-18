using System.Text.RegularExpressions;

namespace SafeVaultBlazor.Services
{
    public class InputValidator
    {
        public string Sanitize(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Remove potentially dangerous characters
            string sanitized = Regex.Replace(input, @"[<>'""]", string.Empty);

            // Enforce length limit
            return sanitized.Length > 100 ? sanitized.Substring(0, 100) : sanitized;
        }

        public bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // ✅ New: Validate password strength
        public bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            // At least 8 characters, one uppercase, one lowercase, one digit
            bool hasUpper = Regex.IsMatch(password, "[A-Z]");
            bool hasLower = Regex.IsMatch(password, "[a-z]");
            bool hasDigit = Regex.IsMatch(password, "[0-9]");

            return password.Length >= 8 && hasUpper && hasLower && hasDigit;
        }

        // ✅ Optional: Validate role (only allow "user" or "admin")
        public bool IsValidRole(string role)
        {
            return role == "user" || role == "admin";
        }
    }
}
