namespace AdmissionSystem.WinForms
{
    partial class ApplicationReviewForm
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
            lblApplicationNumberCaption = new Label();
            lblApplicationNumberValue = new Label();
            lblApplicantNameCaption = new Label();
            lblApplicantNameValue = new Label();
            lblEducationLevelCaption = new Label();
            lblEducationLevelValue = new Label();
            lblCurrentStatusCaption = new Label();
            lblCurrentStatusValue = new Label();
            lblDirections = new Label();
            lstDirections = new ListBox();
            lblResults = new Label();
            dgvResults = new DataGridView();
            lblDocumentCaption = new Label();
            lblDocumentValue = new Label();
            btnOpenPdf = new Button();
            lblNewStatus = new Label();
            cmbNewStatus = new ComboBox();
            lblComment = new Label();
            txtComment = new TextBox();
            btnSave = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(320, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(260, 30);
            lblTitle.Text = "Проверка заявления";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblApplicationNumberCaption
            // 
            lblApplicationNumberCaption.AutoSize = true;
            lblApplicationNumberCaption.Location = new Point(40, 80);
            lblApplicationNumberCaption.Text = "Номер заявления:";
            // 
            // lblApplicationNumberValue
            // 
            lblApplicationNumberValue.AutoSize = true;
            lblApplicationNumberValue.Location = new Point(200, 80);
            lblApplicationNumberValue.Text = "APP-2025-0001";
            // 
            // lblApplicantNameCaption
            // 
            lblApplicantNameCaption.AutoSize = true;
            lblApplicantNameCaption.Location = new Point(40, 115);
            lblApplicantNameCaption.Text = "ФИО:";
            // 
            // lblApplicantNameValue
            // 
            lblApplicantNameValue.AutoSize = true;
            lblApplicantNameValue.Location = new Point(200, 115);
            lblApplicantNameValue.Text = "-";
            // 
            // lblEducationLevelCaption
            // 
            lblEducationLevelCaption.AutoSize = true;
            lblEducationLevelCaption.Location = new Point(40, 150);
            lblEducationLevelCaption.Text = "Уровень образования:";
            // 
            // lblEducationLevelValue
            // 
            lblEducationLevelValue.AutoSize = true;
            lblEducationLevelValue.Location = new Point(200, 150);
            lblEducationLevelValue.Text = "Бакалавриат";
            // 
            // lblCurrentStatusCaption
            // 
            lblCurrentStatusCaption.AutoSize = true;
            lblCurrentStatusCaption.Location = new Point(40, 185);
            lblCurrentStatusCaption.Text = "Текущий статус:";
            // 
            // lblCurrentStatusValue
            // 
            lblCurrentStatusValue.AutoSize = true;
            lblCurrentStatusValue.Location = new Point(200, 185);
            lblCurrentStatusValue.Text = "ПОДАНО";
            // 
            // lblDirections
            // 
            lblDirections.AutoSize = true;
            lblDirections.Location = new Point(40, 230);
            lblDirections.Text = "Направления";
            // 
            // lstDirections
            // 
            lstDirections.FormattingEnabled = true;
            lstDirections.ItemHeight = 15;
            lstDirections.Location = new Point(40, 260);
            lstDirections.Name = "lstDirections";
            lstDirections.Size = new Size(350, 94);
            // 
            // lblResults
            // 
            lblResults.AutoSize = true;
            lblResults.Location = new Point(40, 380);
            lblResults.Text = "Результаты";
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Location = new Point(40, 410);
            dgvResults.MultiSelect = false;
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.Size = new Size(800, 130);
            // 
            // lblDocumentCaption
            // 
            lblDocumentCaption.AutoSize = true;
            lblDocumentCaption.Location = new Point(420, 260);
            lblDocumentCaption.Text = "Документ:";
            // 
            // lblDocumentValue
            // 
            lblDocumentValue.AutoSize = true;
            lblDocumentValue.Location = new Point(510, 260);
            lblDocumentValue.Text = "attestat.pdf";
            // 
            // btnOpenPdf
            // 
            btnOpenPdf.Location = new Point(510, 295);
            btnOpenPdf.Name = "btnOpenPdf";
            btnOpenPdf.Size = new Size(120, 35);
            btnOpenPdf.Text = "Открыть PDF";
            btnOpenPdf.Click += btnOpenPdf_Click;
            // 
            // lblNewStatus
            // 
            lblNewStatus.AutoSize = true;
            lblNewStatus.Location = new Point(420, 80);
            lblNewStatus.Text = "Новый статус:";
            // 
            // cmbNewStatus
            // 
            cmbNewStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNewStatus.FormattingEnabled = true;
            cmbNewStatus.Location = new Point(560, 75);
            cmbNewStatus.Name = "cmbNewStatus";
            cmbNewStatus.Size = new Size(200, 23);
            // 
            // lblComment
            // 
            lblComment.AutoSize = true;
            lblComment.Location = new Point(420, 120);
            lblComment.Text = "Комментарий:";
            // 
            // txtComment
            // 
            txtComment.Location = new Point(420, 150);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(350, 80);
            // 
            // btnSave
            // 
            btnSave.Location = new Point(600, 580);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 40);
            btnSave.Text = "Сохранить";
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(740, 580);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 40);
            btnClose.Text = "Закрыть";
            btnClose.Click += btnClose_Click;
            // 
            // ApplicationReviewForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 700);
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(txtComment);
            Controls.Add(lblComment);
            Controls.Add(cmbNewStatus);
            Controls.Add(lblNewStatus);
            Controls.Add(btnOpenPdf);
            Controls.Add(lblDocumentValue);
            Controls.Add(lblDocumentCaption);
            Controls.Add(dgvResults);
            Controls.Add(lblResults);
            Controls.Add(lstDirections);
            Controls.Add(lblDirections);
            Controls.Add(lblCurrentStatusValue);
            Controls.Add(lblCurrentStatusCaption);
            Controls.Add(lblEducationLevelValue);
            Controls.Add(lblEducationLevelCaption);
            Controls.Add(lblApplicantNameValue);
            Controls.Add(lblApplicantNameCaption);
            Controls.Add(lblApplicationNumberValue);
            Controls.Add(lblApplicationNumberCaption);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ApplicationReviewForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Проверка заявления";
            Load += ApplicationReviewForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblApplicationNumberCaption;
        private Label lblApplicationNumberValue;
        private Label lblApplicantNameCaption;
        private Label lblApplicantNameValue;
        private Label lblEducationLevelCaption;
        private Label lblEducationLevelValue;
        private Label lblCurrentStatusCaption;
        private Label lblCurrentStatusValue;
        private Label lblDirections;
        private ListBox lstDirections;
        private Label lblResults;
        private DataGridView dgvResults;
        private Label lblDocumentCaption;
        private Label lblDocumentValue;
        private Button btnOpenPdf;
        private Label lblNewStatus;
        private ComboBox cmbNewStatus;
        private Label lblComment;
        private TextBox txtComment;
        private Button btnSave;
        private Button btnClose;
    }
}