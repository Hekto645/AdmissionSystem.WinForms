using AdmissionSystem.Data;
using AdmissionSystem.WinForms.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdmissionSystem.WinForms.Data
{
    public class ApplicantRepository
    {
        public void RegisterApplicant(
            string email,
            string password,
            string fullName,
            string passportData,
            string snils,
            string phone,
            string parentFullName,
            string previousEducationPlace)
        {
            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                string insertUserSql = @"
                    INSERT INTO users (email, password_hash, role)
                    VALUES (@email, @password_hash, 'APPLICANT')
                    RETURNING id;
                ";

                long userId;

                using (var userCommand = new NpgsqlCommand(insertUserSql, connection, transaction))
                {
                    userCommand.Parameters.AddWithValue("email", email);
                    userCommand.Parameters.AddWithValue("password_hash", password);

                    userId = (long)userCommand.ExecuteScalar()!;
                }

                string insertApplicantSql = @"
                    INSERT INTO applicants
                    (user_id, full_name, passport_data, snils, phone, parent_full_name, previous_education_place)
                    VALUES
                    (@user_id, @full_name, @passport_data, @snils, @phone, @parent_full_name, @previous_education_place);
                ";

                using (var applicantCommand = new NpgsqlCommand(insertApplicantSql, connection, transaction))
                {
                    applicantCommand.Parameters.AddWithValue("user_id", userId);
                    applicantCommand.Parameters.AddWithValue("full_name", fullName);
                    applicantCommand.Parameters.AddWithValue("passport_data", passportData);
                    applicantCommand.Parameters.AddWithValue("snils", snils);
                    applicantCommand.Parameters.AddWithValue("phone", phone);
                    applicantCommand.Parameters.AddWithValue("parent_full_name", parentFullName);
                    applicantCommand.Parameters.AddWithValue("previous_education_place", previousEducationPlace);

                    applicantCommand.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}