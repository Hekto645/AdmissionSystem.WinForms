namespace AdmissionSystem.WinForms
{
    partial class ApplicationCreateForm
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
            cmbEducationLevel = new ComboBox();
            clbDirections = new CheckedListBox();
            lblDirections = new Label();
            grpResults = new GroupBox();
            dgvResults = new DataGridView();
            btnAddResult = new Button();
            txtScore = new TextBox();
            lblScore = new Label();
            cmbSubject = new ComboBox();
            lblSubject = new Label();
            lblDocument = new Label();
            txtDocumentPath = new TextBox();
            btnBrowseDocument = new Button();
            btnSubmitApplication = new Button();
            btnClear = new Button();
            btnBack = new Button();
            grpResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(320, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(250, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Подача заявления";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEducationLevel
            // 
            lblEducationLevel.AutoSize = true;
            lblEducationLevel.Location = new Point(40, 80);
            lblEducationLevel.Name = "lblEducationLevel";
            lblEducationLevel.Size = new Size(127, 15);
            lblEducationLevel.TabIndex = 1;
            lblEducationLevel.Text = "Уровень образования";
            // 
            // cmbEducationLevel
            // 
            cmbEducationLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEducationLevel.FormattingEnabled = true;
            cmbEducationLevel.Location = new Point(220, 75);
            cmbEducationLevel.Name = "cmbEducationLevel";
            cmbEducationLevel.Size = new Size(250, 23);
            cmbEducationLevel.TabIndex = 2;
            cmbEducationLevel.SelectedIndexChanged += cmbEducationLevel_SelectedIndexChanged;
            // 
            // clbDirections
            // 
            clbDirections.CheckOnClick = true;
            clbDirections.FormattingEnabled = true;
            clbDirections.Location = new Point(40, 160);
            clbDirections.Name = "clbDirections";
            clbDirections.Size = new Size(380, 148);
            clbDirections.TabIndex = 3;
            clbDirections.ItemCheck += clbDirections_ItemCheck;
            // 
            // lblDirections
            // 
            lblDirections.AutoSize = true;
            lblDirections.Location = new Point(40, 130);
            lblDirections.Name = "lblDirections";
            lblDirections.Size = new Size(147, 15);
            lblDirections.TabIndex = 4;
            lblDirections.Text = "Направления подготовки";
            // 
            // grpResults
            // 
            grpResults.Controls.Add(dgvResults);
            grpResults.Controls.Add(btnAddResult);
            grpResults.Controls.Add(txtScore);
            grpResults.Controls.Add(lblScore);
            grpResults.Controls.Add(cmbSubject);
            grpResults.Controls.Add(lblSubject);
            grpResults.Location = new Point(460, 130);
            grpResults.Name = "grpResults";
            grpResults.Size = new Size(380, 260);
            grpResults.TabIndex = 5;
            grpResults.TabStop = false;
            grpResults.Text = "Результаты";
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Location = new Point(20, 165);
            dgvResults.MultiSelect = false;
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.Size = new Size(330, 80);
            dgvResults.TabIndex = 5;
            // 
            // btnAddResult
            // 
            btnAddResult.Location = new Point(110, 110);
            btnAddResult.Name = "btnAddResult";
            btnAddResult.Size = new Size(120, 35);
            btnAddResult.TabIndex = 4;
            btnAddResult.Text = "Добавить";
            btnAddResult.UseVisualStyleBackColor = true;
            btnAddResult.Click += btnAddResult_Click;
            // 
            // txtScore
            // 
            txtScore.Location = new Point(110, 72);
            txtScore.Name = "txtScore";
            txtScore.Size = new Size(170, 23);
            txtScore.TabIndex = 3;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Location = new Point(20, 75);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(34, 15);
            lblScore.TabIndex = 2;
            lblScore.Text = "Балл";
            // 
            // cmbSubject
            // 
            cmbSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubject.FormattingEnabled = true;
            cmbSubject.Location = new Point(110, 30);
            cmbSubject.Name = "cmbSubject";
            cmbSubject.Size = new Size(170, 23);
            cmbSubject.TabIndex = 1;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(20, 35);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(55, 15);
            lblSubject.TabIndex = 0;
            lblSubject.Text = "Предмет";
            // 
            // lblDocument
            // 
            lblDocument.AutoSize = true;
            lblDocument.Location = new Point(40, 360);
            lblDocument.Name = "lblDocument";
            lblDocument.Size = new Size(153, 15);
            lblDocument.TabIndex = 6;
            lblDocument.Text = "Документ об образовании";
            // 
            // txtDocumentPath
            // 
            txtDocumentPath.Location = new Point(40, 390);
            txtDocumentPath.Name = "txtDocumentPath";
            txtDocumentPath.ReadOnly = true;
            txtDocumentPath.Size = new Size(280, 23);
            txtDocumentPath.TabIndex = 7;
            // 
            // btnBrowseDocument
            // 
            btnBrowseDocument.Location = new Point(335, 388);
            btnBrowseDocument.Name = "btnBrowseDocument";
            btnBrowseDocument.Size = new Size(120, 25);
            btnBrowseDocument.TabIndex = 8;
            btnBrowseDocument.Text = "Выбрать PDF";
            btnBrowseDocument.UseVisualStyleBackColor = true;
            btnBrowseDocument.Click += btnBrowseDocument_Click;
            // 
            // btnSubmitApplication
            // 
            btnSubmitApplication.Location = new Point(220, 500);
            btnSubmitApplication.Name = "btnSubmitApplication";
            btnSubmitApplication.Size = new Size(150, 40);
            btnSubmitApplication.TabIndex = 9;
            btnSubmitApplication.Text = "Подать заявление";
            btnSubmitApplication.UseVisualStyleBackColor = true;
            btnSubmitApplication.Click += btnSubmitApplication_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(390, 500);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 40);
            btnClear.TabIndex = 10;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(530, 500);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 40);
            btnBack.TabIndex = 11;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // ApplicationCreateForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 561);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnSubmitApplication);
            Controls.Add(btnBrowseDocument);
            Controls.Add(txtDocumentPath);
            Controls.Add(lblDocument);
            Controls.Add(grpResults);
            Controls.Add(lblDirections);
            Controls.Add(clbDirections);
            Controls.Add(cmbEducationLevel);
            Controls.Add(lblEducationLevel);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ApplicationCreateForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Подача заявления";
            Load += ApplicationCreateForm_Load;
            grpResults.ResumeLayout(false);
            grpResults.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblEducationLevel;
        private ComboBox cmbEducationLevel;
        private CheckedListBox clbDirections;
        private Label lblDirections;
        private GroupBox grpResults;
        private Label lblScore;
        private ComboBox cmbSubject;
        private Label lblSubject;
        private DataGridView dgvResults;
        private Button btnAddResult;
        private TextBox txtScore;
        private Label lblDocument;
        private TextBox txtDocumentPath;
        private Button btnBrowseDocument;
        private Button btnSubmitApplication;
        private Button btnClear;
        private Button btnBack;
    }
}