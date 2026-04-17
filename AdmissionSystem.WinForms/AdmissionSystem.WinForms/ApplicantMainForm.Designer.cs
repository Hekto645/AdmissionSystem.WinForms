namespace AdmissionSystem.WinForms
{
    partial class ApplicantMainForm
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
            lblWelcome = new Label();
            btnCreateApplication = new Button();
            btnMyApplications = new Button();
            btnRefresh = new Button();
            btnLogout = new Button();
            dgvApplications = new DataGridView();
            btnOpenApplication = new Button();
            btnPrintPdf = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvApplications).BeginInit();
            SuspendLayout();




            // lblWelcome
            lblWelcome.Location = new Point(30, 20);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(300, 30);
            lblWelcome.Text = "Добро пожаловать!";

            // btnCreateApplication
            btnCreateApplication.Location = new Point(30, 70);
            btnCreateApplication.Name = "btnCreateApplication";
            btnCreateApplication.Size = new Size(150, 35);
            btnCreateApplication.Text = "Подать заявление";
            btnCreateApplication.Click += btnCreateApplication_Click;

            // btnMyApplications
            btnMyApplications.Location = new Point(190, 70);
            btnMyApplications.Name = "btnMyApplications";
            btnMyApplications.Size = new Size(150, 35);
            btnMyApplications.Text = "Мои заявления";
            btnMyApplications.Click += btnMyApplications_Click;

            // btnRefresh
            btnRefresh.Location = new Point(350, 70);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(140, 35);
            btnRefresh.Text = "Обновить";
            btnRefresh.Click += btnRefresh_Click;

            // btnLogout
            btnLogout.Location = new Point(500, 70);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(80, 35);
            btnLogout.Text = "Выход";
            btnLogout.Click += btnLogout_Click;

            // dgvApplications
            dgvApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApplications.Location = new Point(30, 130);
            dgvApplications.MultiSelect = false;
            dgvApplications.Name = "dgvApplications";
            dgvApplications.ReadOnly = true;
            dgvApplications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvApplications.Size = new Size(740, 250);

            // btnOpenApplication
            btnOpenApplication.Location = new Point(30, 400);
            btnOpenApplication.Name = "btnOpenApplication";
            btnOpenApplication.Size = new Size(120, 35);
            btnOpenApplication.Text = "Открыть";
            btnOpenApplication.Click += btnOpenApplication_Click;

            // btnPrintPdf
            btnPrintPdf.Location = new Point(170, 400);
            btnPrintPdf.Name = "btnPrintPdf";
            btnPrintPdf.Size = new Size(120, 35);
            btnPrintPdf.Text = "Печать PDF";
            btnPrintPdf.Click += btnPrintPdf_Click;

            // ApplicantMainForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(btnPrintPdf);
            Controls.Add(btnOpenApplication);
            Controls.Add(dgvApplications);
            Controls.Add(btnLogout);
            Controls.Add(btnRefresh);
            Controls.Add(btnMyApplications);
            Controls.Add(btnCreateApplication);
            Controls.Add(lblWelcome);
            Name = "ApplicantMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Личный кабинет абитуриента";

            Load += ApplicantMainForm_Load;

            ((System.ComponentModel.ISupportInitialize)dgvApplications).EndInit();
            ResumeLayout(false);
        }

        private Label lblWelcome;
        private Button btnCreateApplication;
        private Button btnMyApplications;
        private Button btnRefresh;
        private Button btnLogout;
        private DataGridView dgvApplications;
        private Button btnOpenApplication;
        private Button btnPrintPdf;
    }
}