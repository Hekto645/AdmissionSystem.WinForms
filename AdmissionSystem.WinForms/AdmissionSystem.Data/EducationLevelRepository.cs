using AdmissionSystem.Data;
using AdmissionSystem.WinForms.Models;
using Npgsql;
using System.Collections.Generic;

namespace AdmissionSystem.WinForms.Data
{
    public class EducationLevelRepository
    {
        public List<EducationLevel> GetAll()
        {
            List<EducationLevel> levels = new List<EducationLevel>();

            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string sql = "SELECT id, name FROM education_levels ORDER BY id";

            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                levels.Add(new EducationLevel
                {
                    Id = reader.GetInt64(0),
                    Name = reader.GetString(1)
                });
            }

            return levels;
        }

        public void Add(string name)
        {
            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string sql = @"
                INSERT INTO education_levels (name)
                VALUES (@name);
            ";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("name", name);
            command.ExecuteNonQuery();
        }

        public void Update(long id, string name)
        {
            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string sql = @"
                UPDATE education_levels
                SET name = @name
                WHERE id = @id;
            ";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            command.Parameters.AddWithValue("name", name);
            command.ExecuteNonQuery();
        }

        public void Delete(long id)
        {
            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string sql = "DELETE FROM education_levels WHERE id = @id;";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            command.ExecuteNonQuery();
        }
    }
}