using MySql.Data.MySqlClient;
using SafeVaultApi.Models;

namespace SafeVaultApi.Services
{
    public class DatabaseHandler
    {
        private readonly string _connectionString;

        public DatabaseHandler(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        // Insert user with hashed password and role
        public void InsertUser(string username, string email, string passwordHash, string role = "user")
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string query = "INSERT INTO Users (Username, Email, PasswordHash, Role) VALUES (@Username, @Email, @PasswordHash, @Role)";
            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
            cmd.Parameters.AddWithValue("@Role", role);

            cmd.ExecuteNonQuery();
        }

        // Get all users (including role, but not exposing password hash)
        public List<User> GetAllUsers()
        {
            var users = new List<User>();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string query = "SELECT UserId, Username, Email, Role FROM Users";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new User
                {
                    UserId = reader.GetInt32("UserId"),
                    Username = reader.GetString("Username"),
                    Email = reader.GetString("Email"),
                    Role = reader.GetString("Role")
                });
            }

            return users;
        }

        // Get single user by username (for login)
        public User? GetUserByUsername(string username)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string query = "SELECT UserId, Username, Email, PasswordHash, Role FROM Users WHERE Username=@Username";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Username", username);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    UserId = reader.GetInt32("UserId"),
                    Username = reader.GetString("Username"),
                    Email = reader.GetString("Email"),
                    PasswordHash = reader.GetString("PasswordHash"),
                    Role = reader.GetString("Role")
                };
            }

            return null;
        }
    }
}
