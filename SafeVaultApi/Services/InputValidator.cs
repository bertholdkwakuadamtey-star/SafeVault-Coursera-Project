using System.Text.RegularExpressions;

namespace SafeVaultApi.Services
{
    public class InputValidator
    {
        public string Sanitize(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            string sanitized = Regex.Replace(input, @"[<>'""]", string.Empty);
            return sanitized.Length > 100 ? sanitized.Substring(0, 100) : sanitized;
        }

        public bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
