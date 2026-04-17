namespace AdmissionSystem.WinForms
{
    partial class EducationLevelsForm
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
            lblLevelName = new Label();
            txtLevelName = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            dgvEducationLevels = new DataGridView();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEducationLevels).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(190, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(220, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Уровни образования";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLevelName
            // 
            lblLevelName.AutoSize = true;
            lblLevelName.Location = new Point(60, 80);
            lblLevelName.Name = "lblLevelName";
            lblLevelName.Size = new Size(89, 15);
            lblLevelName.TabIndex = 1;
            lblLevelName.Text = "Наименование:";
            // 
            // txtLevelName
            // 
            txtLevelName.Location = new Point(180, 75);
            txtLevelName.Name = "txtLevelName";
            txtLevelName.Size = new Size(250, 23);
            txtLevelName.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(60, 130);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 35);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(185, 130);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 35);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(310, 130);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 35);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(435, 130);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 35);
            btnClear.TabIndex = 6;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvEducationLevels
            // 
            dgvEducationLevels.AllowUserToAddRows = false;
            dgvEducationLevels.AllowUserToDeleteRows = false;
            dgvEducationLevels.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEducationLevels.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEducationLevels.Location = new Point(60, 190);
            dgvEducationLevels.MultiSelect = false;
            dgvEducationLevels.Name = "dgvEducationLevels";
            dgvEducationLevels.ReadOnly = true;
            dgvEducationLevels.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEducationLevels.Size = new Size(485, 150);
            dgvEducationLevels.TabIndex = 7;
            dgvEducationLevels.CellClick += dgvEducationLevels_CellClick;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(425, 360);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 35);
            btnClose.TabIndex = 8;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // EducationLevelsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 450);
            Controls.Add(btnClose);
            Controls.Add(dgvEducationLevels);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(txtLevelName);
            Controls.Add(lblLevelName);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "EducationLevelsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Уровни образования";
            Load += EducationLevelsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEducationLevels).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblLevelName;
        private TextBox txtLevelName;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private DataGridView dgvEducationLevels;
        private Button btnClose;
    }
}