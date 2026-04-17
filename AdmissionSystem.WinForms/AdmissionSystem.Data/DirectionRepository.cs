using AdmissionSystem.Data;
using AdmissionSystem.WinForms.Models;
using Npgsql;
using System.Collections.Generic;

namespace AdmissionSystem.WinForms.Data
{
    public class DirectionRepository
    {
        public List<Direction> GetAll()
        {
            List<Direction> list = new List<Direction>();

            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string sql = @"
                SELECT id, code, name, profile, education_level_id
                FROM directions
                ORDER BY code;
            ";

            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Direction
                {
                    Id = reader.GetInt64(0),
                    Code = reader.GetString(1),
                    Name = reader.GetString(2),
                    Profile = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    EducationLevelId = reader.GetInt64(4)
                });
            }

            return list;
        }

        public List<Direction> GetByEducationLevel(long levelId)
        {
            List<Direction> list = new List<Direction>();

            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string sql = @"
                SELECT id, code, name, profile, education_level_id
                FROM directions
                WHERE education_level_id = @levelId
                ORDER BY code;
            ";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("levelId", levelId);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Direction
                {
                    Id = reader.GetInt64(0),
                    Code = reader.GetString(1),
                    Name = reader.GetString(2),
                    Profile = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    EducationLevelId = reader.GetInt64(4)
                });
            }

            return list;
        }

        public void Add(Direction direction)
        {
            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string sql = @"
                INSERT INTO directions (code, name, profile, education_level_id)
                VALUES (@code, @name, @profile, @education_level_id);
            ";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("code", direction.Code);
            command.Parameters.AddWithValue("name", direction.Name);

            if (string.IsNullOrWhiteSpace(direction.Profile))
                command.Parameters.AddWithValue("profile", DBNull.Value);
            else
                command.Parameters.AddWithValue("profile", direction.Profile);

            command.Parameters.AddWithValue("education_level_id", direction.EducationLevelId);

            command.ExecuteNonQuery();
        }

        public void Update(Direction direction)
        {
            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string sql = @"
                UPDATE directions
                SET code = @code,
                    name = @name,
                    profile = @profile,
                    education_level_id = @education_level_id
                WHERE id = @id;
            ";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", direction.Id);
            command.Parameters.AddWithValue("code", direction.Code);
            command.Parameters.AddWithValue("name", direction.Name);

            if (string.IsNullOrWhiteSpace(direction.Profile))
                command.Parameters.AddWithValue("profile", DBNull.Value);
            else
                command.Parameters.AddWithValue("profile", direction.Profile);

            command.Parameters.AddWithValue("education_level_id", direction.EducationLevelId);

            command.ExecuteNonQuery();
        }

        public void Delete(long id)
        {
            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string sql = "DELETE FROM directions WHERE id = @id;";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            command.ExecuteNonQuery();
        }
    }
}