namespace AdmissionSystem.WinForms
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblEducationLevel = new Label();
            lblFullName = new Label();
            lblPassport = new Label();
            lblSnils = new Label();
            lblEmail = new Label();
            lblPhone = new Label();
            lblPassword = new Label();
            lblConfirmPassword = new Label();
            lblParentName = new Label();
            lblEducationPlace = new Label();

            txtFullName = new TextBox();
            txtPassport = new TextBox();
            txtSnils = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            txtParentName = new TextBox();
            txtEducationPlace = new TextBox();

            cmbEducationLevel = new ComboBox();

            btnRegister = new Button();
            btnBack = new Button();

            SuspendLayout();

            // Заголовок
            lblTitle.Location = new Point(150, 20);
            lblTitle.Size = new Size(300, 30);
            lblTitle.Text = "Регистрация абитуриента";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Уровень образования
            lblEducationLevel.Location = new Point(80, 80);
            lblEducationLevel.Text = "Уровень образования";

            cmbEducationLevel.Location = new Point(250, 75);
            cmbEducationLevel.Size = new Size(250, 23);
            cmbEducationLevel.DropDownStyle = ComboBoxStyle.DropDownList;

            // ФИО
            lblFullName.Location = new Point(80, 125);
            lblFullName.Text = "ФИО";

            txtFullName.Location = new Point(250, 120);
            txtFullName.Size = new Size(250, 23);

            // Паспорт
            lblPassport.Location = new Point(80, 170);
            lblPassport.Text = "Паспортные данные";

            txtPassport.Location = new Point(250, 165);
            txtPassport.Size = new Size(250, 23);

            // СНИЛС
            lblSnils.Location = new Point(80, 215);
            lblSnils.Text = "СНИЛС";

            txtSnils.Location = new Point(250, 210);
            txtSnils.Size = new Size(250, 23);

            // Email
            lblEmail.Location = new Point(80, 260);
            lblEmail.Text = "Почта";

            txtEmail.Location = new Point(250, 255);
            txtEmail.Size = new Size(250, 23);

            // Телефон
            lblPhone.Location = new Point(80, 305);
            lblPhone.Text = "Телефон";

            txtPhone.Location = new Point(250, 300);
            txtPhone.Size = new Size(250, 23);

            // Пароль
            lblPassword.Location = new Point(80, 350);
            lblPassword.Text = "Пароль";

            txtPassword.Location = new Point(250, 345);
            txtPassword.Size = new Size(250, 23);
            txtPassword.UseSystemPasswordChar = true;

            // Подтверждение
            lblConfirmPassword.Location = new Point(80, 395);
            lblConfirmPassword.Text = "Подтверждение пароля";

            txtConfirmPassword.Location = new Point(250, 390);
            txtConfirmPassword.Size = new Size(250, 23);
            txtConfirmPassword.UseSystemPasswordChar = true;

            // Родитель
            lblParentName.Location = new Point(80, 440);
            lblParentName.Text = "ФИО родителя";

            txtParentName.Location = new Point(250, 435);
            txtParentName.Size = new Size(250, 23);

            // Учебное заведение
            lblEducationPlace.Location = new Point(80, 485);
            lblEducationPlace.Text = "Оконченное учреждение";

            txtEducationPlace.Location = new Point(250, 480);
            txtEducationPlace.Size = new Size(250, 23);

            // Кнопка регистрации
            btnRegister.Location = new Point(130, 560);
            btnRegister.Size = new Size(160, 40);
            btnRegister.Text = "Зарегистрироваться";
            btnRegister.Click += btnRegister_Click;

            // Назад
            btnBack.Location = new Point(310, 560);
            btnBack.Size = new Size(160, 40);
            btnBack.Text = "Назад";
            btnBack.Click += btnBack_Click;

            // Форма
            ClientSize = new Size(584, 661);
            Controls.Add(lblTitle);
            Controls.Add(lblEducationLevel);
            Controls.Add(cmbEducationLevel);
            Controls.Add(lblFullName);
            Controls.Add(txtFullName);
            Controls.Add(lblPassport);
            Controls.Add(txtPassport);
            Controls.Add(lblSnils);
            Controls.Add(txtSnils);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtConfirmPassword);
            Controls.Add(lblParentName);
            Controls.Add(txtParentName);
            Controls.Add(lblEducationPlace);
            Controls.Add(txtEducationPlace);
            Controls.Add(btnRegister);
            Controls.Add(btnBack);

            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Text = "Регистрация";

            Load += RegisterForm_Load;

            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblEducationLevel;
        private Label lblFullName;
        private Label lblPassport;
        private Label lblSnils;
        private Label lblEmail;
        private Label lblPhone;
        private Label lblPassword;
        private Label lblConfirmPassword;
        private Label lblParentName;
        private Label lblEducationPlace;

        private TextBox txtFullName;
        private TextBox txtPassport;
        private TextBox txtSnils;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private TextBox txtParentName;
        private TextBox txtEducationPlace;

        private ComboBox cmbEducationLevel;

        private Button btnRegister;
        private Button btnBack;
    }
}