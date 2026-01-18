using BCrypt.Net;
using SafeVaultApi.Models;
namespace SafeVaultApi.Services
{
    public class AuthService
    {
        private readonly DatabaseHandler _db;

        public AuthService(DatabaseHandler db)
        {
            _db = db;
        }

        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool VerifyPassword(string password, string storedHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, storedHash);
        }

        public bool Authenticate(string username, string password)
        {
            var user = _db.GetUserByUsername(username);
            if (user == null) return false;

            return VerifyPassword(password, user.PasswordHash);
        }
    }
}
