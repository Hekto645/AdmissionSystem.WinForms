namespace AdmissionSystem.WinForms
{
    partial class AdminMainForm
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
            btnAllApplications = new Button();
            btnDirections = new Button();
            btnEducationLevels = new Button();
            btnRefresh = new Button();
            btnLogout = new Button();
            lblSearchNumber = new Label();
            txtSearchNumber = new TextBox();
            btnSearch = new Button();
            lblStatusFilter = new Label();
            cmbStatusFilter = new ComboBox();
            lblDateFilter = new Label();
            dtpFilterDate = new DateTimePicker();
            dgvApplications = new DataGridView();
            btnOpenApplication = new Button();
            btnChangeStatus = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvApplications).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(390, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 30);
            lblTitle.Text = "Панель приемной комиссии";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAllApplications
            // 
            btnAllApplications.Location = new Point(30, 70);
            btnAllApplications.Name = "btnAllApplications";
            btnAllApplications.Size = new Size(130, 35);
            btnAllApplications.Text = "Все заявления";
            btnAllApplications.Click += btnAllApplications_Click;
            // 
            // btnDirections
            // 
            btnDirections.Location = new Point(175, 70);
            btnDirections.Name = "btnDirections";
            btnDirections.Size = new Size(130, 35);
            btnDirections.Text = "Направления";
            btnDirections.Click += btnDirections_Click;
            // 
            // btnEducationLevels
            // 
            btnEducationLevels.Location = new Point(320, 70);
            btnEducationLevels.Name = "btnEducationLevels";
            btnEducationLevels.Size = new Size(160, 35);
            btnEducationLevels.Text = "Уровни образования";
            btnEducationLevels.Click += btnEducationLevels_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(495, 70);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 35);
            btnRefresh.Text = "Обновить";
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(960, 70);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 35);
            btnLogout.Text = "Выход";
            btnLogout.Click += btnLogout_Click;
            // 
            // lblSearchNumber
            // 
            lblSearchNumber.AutoSize = true;
            lblSearchNumber.Location = new Point(30, 130);
            lblSearchNumber.Name = "lblSearchNumber";
            lblSearchNumber.Size = new Size(104, 15);
            lblSearchNumber.Text = "Поиск по номеру:";
            // 
            // txtSearchNumber
            // 
            txtSearchNumber.Location = new Point(150, 125);
            txtSearchNumber.Name = "txtSearchNumber";
            txtSearchNumber.Size = new Size(180, 23);
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(350, 123);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 32);
            btnSearch.Text = "Найти";
            btnSearch.Click += btnSearch_Click;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Location = new Point(480, 130);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(47, 15);
            lblStatusFilter.Text = "Статус:";
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Location = new Point(550, 125);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(170, 23);
            // 
            // lblDateFilter
            // 
            lblDateFilter.AutoSize = true;
            lblDateFilter.Location = new Point(750, 130);
            lblDateFilter.Name = "lblDateFilter";
            lblDateFilter.Size = new Size(36, 15);
            lblDateFilter.Text = "Дата:";
            // 
            // dtpFilterDate
            // 
            dtpFilterDate.Location = new Point(810, 125);
            dtpFilterDate.Name = "dtpFilterDate";
            dtpFilterDate.Size = new Size(250, 23);
            // 
            // dgvApplications
            // 
            dgvApplications.AllowUserToAddRows = false;
            dgvApplications.AllowUserToDeleteRows = false;
            dgvApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApplications.Location = new Point(30, 180);
            dgvApplications.MultiSelect = false;
            dgvApplications.Name = "dgvApplications";
            dgvApplications.ReadOnly = true;
            dgvApplications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvApplications.Size = new Size(1030, 340);
            // 
            // btnOpenApplication
            // 
            btnOpenApplication.Location = new Point(30, 550);
            btnOpenApplication.Name = "btnOpenApplication";
            btnOpenApplication.Size = new Size(120, 35);
            btnOpenApplication.Text = "Открыть";
            btnOpenApplication.Click += btnOpenApplication_Click;
            // 
            // btnChangeStatus
            // 
            btnChangeStatus.Location = new Point(170, 550);
            btnChangeStatus.Name = "btnChangeStatus";
            btnChangeStatus.Size = new Size(150, 35);
            btnChangeStatus.Text = "Изменить статус";
            btnChangeStatus.Click += btnChangeStatus_Click;
            // 
            // AdminMainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 650);
            Controls.Add(btnChangeStatus);
            Controls.Add(btnOpenApplication);
            Controls.Add(dgvApplications);
            Controls.Add(dtpFilterDate);
            Controls.Add(lblDateFilter);
            Controls.Add(cmbStatusFilter);
            Controls.Add(lblStatusFilter);
            Controls.Add(btnSearch);
            Controls.Add(txtSearchNumber);
            Controls.Add(lblSearchNumber);
            Controls.Add(btnLogout);
            Controls.Add(btnRefresh);
            Controls.Add(btnEducationLevels);
            Controls.Add(btnDirections);
            Controls.Add(btnAllApplications);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Панель приемной комиссии";
            Load += AdminMainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvApplications).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Button btnAllApplications;
        private Button btnDirections;
        private Button btnEducationLevels;
        private Button btnRefresh;
        private Button btnLogout;
        private Label lblSearchNumber;
        private TextBox txtSearchNumber;
        private Button btnSearch;
        private Label lblStatusFilter;
        private ComboBox cmbStatusFilter;
        private Label lblDateFilter;
        private DateTimePicker dtpFilterDate;
        private DataGridView dgvApplications;
        private Button btnOpenApplication;
        private Button btnChangeStatus;
    }
}