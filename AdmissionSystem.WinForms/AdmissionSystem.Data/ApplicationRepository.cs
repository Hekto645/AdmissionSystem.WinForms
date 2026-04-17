using AdmissionSystem.Data;
using AdmissionSystem.WinForms.Models;
using Npgsql;
using System;
using System.Collections.Generic;

namespace AdmissionSystem.WinForms.Data
{
    public class ApplicationRepository
    {
        // ================= СОЗДАНИЕ ЗАЯВЛЕНИЯ =================
        public void CreateApplication(
            string applicationNumber,
            long applicantId,
            long educationLevelId,
            long? assignedStaffId,
            List<(long directionId, int priorityNo)> directions,
            List<(string scoreType, string? subjectName, decimal scoreValue)> results,
            string fileName,
            string filePath)
        {
            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                long applicationId;

                string insertApplicationSql = @"
                    INSERT INTO applications
                    (
                        application_number,
                        applicant_id,
                        education_level_id,
                        status,
                        comment_text,
                        assigned_staff_id
                    )
                    VALUES
                    (
                        @application_number,
                        @applicant_id,
                        @education_level_id,
                        'ПОДАНО',
                        NULL,
                        @assigned_staff_id
                    )
                    RETURNING id;
                ";

                using (var cmd = new NpgsqlCommand(insertApplicationSql, connection, transaction))
                {
                    cmd.Parameters.AddWithValue("application_number", applicationNumber);
                    cmd.Parameters.AddWithValue("applicant_id", applicantId);
                    cmd.Parameters.AddWithValue("education_level_id", educationLevelId);

                    if (assignedStaffId.HasValue)
                        cmd.Parameters.AddWithValue("assigned_staff_id", assignedStaffId.Value);
                    else
                        cmd.Parameters.AddWithValue("assigned_staff_id", DBNull.Value);

                    applicationId = (long)cmd.ExecuteScalar()!;
                }

                foreach (var dir in directions)
                {
                    string sql = @"
                        INSERT INTO application_directions
                        (application_id, direction_id, priority_no)
                        VALUES (@app_id, @dir_id, @priority);
                    ";

                    using var cmd = new NpgsqlCommand(sql, connection, transaction);
                    cmd.Parameters.AddWithValue("app_id", applicationId);
                    cmd.Parameters.AddWithValue("dir_id", dir.directionId);
                    cmd.Parameters.AddWithValue("priority", dir.priorityNo);
                    cmd.ExecuteNonQuery();
                }

                foreach (var r in results)
                {
                    string sql = @"
                        INSERT INTO application_results
                        (application_id, score_type, subject_name, score_value)
                        VALUES (@app_id, @type, @subject, @value);
                    ";

                    using var cmd = new NpgsqlCommand(sql, connection, transaction);
                    cmd.Parameters.AddWithValue("app_id", applicationId);
                    cmd.Parameters.AddWithValue("type", r.scoreType);

                    if (string.IsNullOrWhiteSpace(r.subjectName))
                        cmd.Parameters.AddWithValue("subject", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("subject", r.subjectName);

                    cmd.Parameters.AddWithValue("value", r.scoreValue);
                    cmd.ExecuteNonQuery();
                }

                string docSql = @"
                    INSERT INTO application_documents
                    (application_id, document_type, file_name, file_path)
                    VALUES (@app_id, 'DOCUMENT_EDUCATION', @name, @path);
                ";

                using (var cmd = new NpgsqlCommand(docSql, connection, transaction))
                {
                    cmd.Parameters.AddWithValue("app_id", applicationId);
                    cmd.Parameters.AddWithValue("name", fileName);
                    cmd.Parameters.AddWithValue("path", filePath);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // ================= СПИСОК ЗАЯВЛЕНИЙ АБИТУРИЕНТА =================
        public List<ApplicationListItem> GetApplicationsByApplicantId(long applicantId)
        {
            List<ApplicationListItem> list = new();

            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string sql = @"
                SELECT 
                    a.id,
                    a.application_number,
                    el.name,
                    a.status,
                    COALESCE(a.comment_text, ''),
                    a.submitted_at
                FROM applications a
                JOIN education_levels el ON el.id = a.education_level_id
                WHERE a.applicant_id = @applicant_id
                ORDER BY a.submitted_at DESC;
            ";

            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("applicant_id", applicantId);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new ApplicationListItem
                {
                    Id = reader.GetInt64(0),
                    ApplicationNumber = reader.GetString(1),
                    EducationLevelName = reader.GetString(2),
                    Status = reader.GetString(3),
                    CommentText = reader.GetString(4),
                    SubmittedAt = reader.GetDateTime(5)
                });
            }

            return list;
        }

        // ================= СПИСОК ВСЕХ ЗАЯВЛЕНИЙ =================
        public List<ApplicationListItem> GetAllApplications()
        {
            List<ApplicationListItem> list = new();

            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string sql = @"
                SELECT 
                    a.id,
                    a.application_number,
                    el.name,
                    a.status,
                    COALESCE(a.comment_text, ''),
                    a.submitted_at
                FROM applications a
                JOIN education_levels el ON el.id = a.education_level_id
                ORDER BY a.submitted_at DESC;
            ";

            using var cmd = new NpgsqlCommand(sql, connection);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new ApplicationListItem
                {
                    Id = reader.GetInt64(0),
                    ApplicationNumber = reader.GetString(1),
                    EducationLevelName = reader.GetString(2),
                    Status = reader.GetString(3),
                    CommentText = reader.GetString(4),
                    SubmittedAt = reader.GetDateTime(5)
                });
            }

            return list;
        }

        // ================= ДЕТАЛИ ЗАЯВЛЕНИЯ =================
        public ApplicationDetails? GetApplicationDetailsById(long applicationId)
        {
            ApplicationDetails? details = null;

            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string appSql = @"
                SELECT
                    a.id,
                    a.application_number,
                    el.name,
                    a.status,
                    COALESCE(a.comment_text, ''),
                    a.submitted_at
                FROM applications a
                JOIN education_levels el ON el.id = a.education_level_id
                WHERE a.id = @application_id;
            ";

            using (var cmd = new NpgsqlCommand(appSql, connection))
            {
                cmd.Parameters.AddWithValue("application_id", applicationId);

                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    details = new ApplicationDetails
                    {
                        Id = reader.GetInt64(0),
                        ApplicationNumber = reader.GetString(1),
                        EducationLevelName = reader.GetString(2),
                        Status = reader.GetString(3),
                        CommentText = reader.GetString(4),
                        SubmittedAt = reader.GetDateTime(5)
                    };
                }
            }

            if (details == null)
                return null;

            string dirSql = @"
                SELECT d.code, d.name, COALESCE(d.profile, '')
                FROM application_directions ad
                JOIN directions d ON d.id = ad.direction_id
                WHERE ad.application_id = @application_id
                ORDER BY ad.priority_no;
            ";

            using (var cmd = new NpgsqlCommand(dirSql, connection))
            {
                cmd.Parameters.AddWithValue("application_id", applicationId);

                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string code = reader.GetString(0);
                    string name = reader.GetString(1);
                    string profile = reader.GetString(2);

                    string text = string.IsNullOrWhiteSpace(profile)
                        ? $"{code} {name}"
                        : $"{code} {name} ({profile})";

                    details.Directions.Add(text);
                }
            }

            string resultSql = @"
                SELECT COALESCE(subject_name, score_type), score_value
                FROM application_results
                WHERE application_id = @application_id;
            ";

            using (var cmd = new NpgsqlCommand(resultSql, connection))
            {
                cmd.Parameters.AddWithValue("application_id", applicationId);

                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    details.Results.Add(new ApplicationResultItem
                    {
                        SubjectName = reader.GetString(0),
                        ScoreValue = reader.GetDecimal(1)
                    });
                }
            }

            string docSql = @"
                SELECT file_name, file_path
                FROM application_documents
                WHERE application_id = @application_id
                LIMIT 1;
            ";

            using (var cmd = new NpgsqlCommand(docSql, connection))
            {
                cmd.Parameters.AddWithValue("application_id", applicationId);

                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    details.DocumentFileName = reader.GetString(0);
                    details.DocumentFilePath = reader.GetString(1);
                }
            }

            return details;
        }

        // ================= ИЗМЕНЕНИЕ СТАТУСА =================
        public void UpdateApplicationStatus(long applicationId, string status, string commentText)
        {
            using var connection = DbConnectionFactory.GetConnection();
            connection.Open();

            string sql = @"
                UPDATE applications
                SET status = @status,
                    comment_text = @comment_text,
                    updated_at = CURRENT_TIMESTAMP
                WHERE id = @application_id;
            ";

            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("status", status);
            cmd.Parameters.AddWithValue(
                "comment_text",
                string.IsNullOrWhiteSpace(commentText) ? DBNull.Value : commentText
            );
            cmd.Parameters.AddWithValue("application_id", applicationId);

            cmd.ExecuteNonQuery();
        }
    }
}