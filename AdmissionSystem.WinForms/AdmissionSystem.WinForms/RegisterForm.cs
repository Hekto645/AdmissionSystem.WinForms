using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AdmissionSystem.WinForms.Data;
using AdmissionSystem.WinForms.Models;

namespace AdmissionSystem.WinForms
{
    public partial class RegisterForm : Form
    {
        private List<EducationLevel> educationLevels = new List<EducationLevel>();

        public RegisterForm()
        {
            InitializeComponent();

            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            LoadEducationLevels();
        }

        private void LoadEducationLevels()
        {
            try
            {
                EducationLevelRepository repository = new EducationLevelRepository();
                educationLevels = repository.GetAll();

                cmbEducationLevel.DataSource = educationLevels;
                cmbEducationLevel.DisplayMember = "Name";
                cmbEducationLevel.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки уровней образования:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string passport = txtPassport.Text.Trim();
            string snils = txtSnils.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();
            string parentName = txtParentName.Text.Trim();
            string educationPlace = txtEducationPlace.Text.Trim();

            if (cmbEducationLevel.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите уровень образования.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(passport) ||
                string.IsNullOrWhiteSpace(snils) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword) ||
                string.IsNullOrWhiteSpace(parentName) ||
                string.IsNullOrWhiteSpace(educationPlace))
            {
                MessageBox.Show(
                    "Заполните все поля.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show(
                    "Пароли не совпадают.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ApplicantRepository repository = new ApplicantRepository();

                repository.RegisterApplicant(
                    email,
                    password,
                    fullName,
                    passport,
                    snils,
                    phone,
                    parentName,
                    educationPlace
                );

                MessageBox.Show(
                    "Регистрация прошла успешно.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка регистрации:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            Close();
        }
    }
}