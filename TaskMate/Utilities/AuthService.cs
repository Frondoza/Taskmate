using System;
using System.Data;
using System.Security.Cryptography;
using MySqlConnector;

namespace TaskMate.Utilities;

internal static class AuthService
{
    public static bool Register(string name, string email, string password)
    {
        var existingUser = Database.Query(
            "SELECT user_id FROM users WHERE email=@email",
            Database.P("@email", email));

        if (existingUser.Rows.Count > 0)
            return false;

        byte[] salt = RandomNumberGenerator.GetBytes(16);

        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            100000,
            HashAlgorithmName.SHA256,
            32);

        string passwordHash =
            Convert.ToBase64String(salt) + ":" +
            Convert.ToBase64String(hash);

        int userId = 0;

        using (var connection = Database.Open())
        {
            using var command = new MySqlCommand(
                "INSERT INTO users (name, email, password_hash) VALUES (@name, @email, @hash); SELECT LAST_INSERT_ID();",
                connection);

            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@hash", passwordHash);

            userId = Convert.ToInt32(command.ExecuteScalar());
        }

        Database.Execute(
            "INSERT INTO categories (user_id, category_name, description) VALUES (@uid, 'General', 'Default category')",
            Database.P("@uid", userId));

        return true;
    }

    public static int? Login(string email, string password)
    {
        DataTable result = Database.Query(
            "SELECT user_id, password_hash FROM users WHERE email=@email",
            Database.P("@email", email));

        if (result.Rows.Count == 0)
            return null;

        string storedHash = result.Rows[0]["password_hash"].ToString() ?? "";

        string[] parts = storedHash.Split(':');

        if (parts.Length != 2)
            return null;

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expectedHash = Convert.FromBase64String(parts[1]);

        byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            100000,
            HashAlgorithmName.SHA256,
            32);

        if (!CryptographicOperations.FixedTimeEquals(actualHash, expectedHash))
            return null;

        return Convert.ToInt32(result.Rows[0]["user_id"]);
    }
}
