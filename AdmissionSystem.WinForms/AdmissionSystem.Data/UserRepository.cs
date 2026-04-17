using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdmissionSystem.Models;
using Npgsql;

namespace AdmissionSystem.Data
{
    public class UserRepository
    {
        public User? GetByEmail(string email)
        {
            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string sql = @"
                SELECT id, email, password_hash, role, created_at
                FROM users
                WHERE email = @email
                LIMIT 1;
            ";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("email", email);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new User
                {
                    Id = reader.GetInt64(0),
                    Email = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    Role = reader.GetString(3),
                    CreatedAt = reader.GetDateTime(4)
                };
            }

            return null;
        }
    }
}