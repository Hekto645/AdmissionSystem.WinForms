using AdmissionSystem.Data;
using AdmissionSystem.WinForms.Data;
using Npgsql;
using System;
using System.Windows.Forms;

namespace AdmissionSystem.WinForms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void bthLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Введите почту и пароль",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var connection = DbConnectionFactory.GetConnection();
                connection.Open();

                string sql = @"
                    SELECT id, role
                    FROM users
                    WHERE email = @email
                      AND password_hash = @password
                ";

                using var cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("email", email);
                cmd.Parameters.AddWithValue("password", password);

                using var reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    MessageBox.Show(
                        "Неверная почта или пароль",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                long userId = reader.GetInt64(0);
                string role = reader.GetString(1);

                // 🔥 сохраняем в сессию
                Session.UserId = userId;
                Session.Role = role;

                reader.Close();

                // 🔀 переход по ролям
                if (role == "APPLICANT")
                {
                    new ApplicantMainForm().Show();
                }
                else if (role == "COMMISSION")
                {
                    new AdminMainForm().Show();
                }
                else
                {
                    MessageBox.Show("Неизвестная роль");
                    return;
                }

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при входе:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            new RegisterForm().Show();
            this.Hide();
        }
    }
}