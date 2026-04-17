namespace AdmissionSystem.WinForms
{
    partial class DirectionsForm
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
            lblCode = new Label();
            txtCode = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblProfile = new Label();
            txtProfile = new TextBox();
            lblEducationLevel = new Label();
            cmbEducationLevel = new ComboBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnClose = new Button();
            dgvDirections = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDirections).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(320, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Направления подготовки";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCode
            // 
            lblCode.AutoSize = true;
            lblCode.Location = new Point(80, 80);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(31, 15);
            lblCode.TabIndex = 1;
            lblCode.Text = "Код:";
            // 
            // txtCode
            // 
            txtCode.Location = new Point(200, 75);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(300, 23);
            txtCode.TabIndex = 2;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(80, 120);
            lblName.Name = "lblName";
            lblName.Size = new Size(89, 15);
            lblName.TabIndex = 3;
            lblName.Text = "Наименование:";
            // 
            // txtName
            // 
            txtName.Location = new Point(200, 115);
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 23);
            txtName.TabIndex = 4;
            // 
            // lblProfile
            // 
            lblProfile.AutoSize = true;
            lblProfile.Location = new Point(80, 160);
            lblProfile.Name = "lblProfile";
            lblProfile.Size = new Size(57, 15);
            lblProfile.TabIndex = 5;
            lblProfile.Text = "Профиль:";
            // 
            // txtProfile
            // 
            txtProfile.Location = new Point(200, 155);
            txtProfile.Name = "txtProfile";
            txtProfile.Size = new Size(300, 23);
            txtProfile.TabIndex = 6;
            // 
            // lblEducationLevel
            // 
            lblEducationLevel.AutoSize = true;
            lblEducationLevel.Location = new Point(80, 200);
            lblEducationLevel.Name = "lblEducationLevel";
            lblEducationLevel.Size = new Size(56, 15);
            lblEducationLevel.TabIndex = 7;
            lblEducationLevel.Text = "Уровень:";
            // 
            // cmbEducationLevel
            // 
            cmbEducationLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEducationLevel.FormattingEnabled = true;
            cmbEducationLevel.Location = new Point(200, 195);
            cmbEducationLevel.Name = "cmbEducationLevel";
            cmbEducationLevel.Size = new Size(300, 23);
            cmbEducationLevel.TabIndex = 8;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(80, 250);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 35);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(210, 250);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 35);
            btnEdit.TabIndex = 10;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(340, 250);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 35);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(470, 250);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 35);
            btnClear.TabIndex = 12;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(750, 510);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 35);
            btnClose.TabIndex = 13;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // dgvDirections
            // 
            dgvDirections.AllowUserToAddRows = false;
            dgvDirections.AllowUserToDeleteRows = false;
            dgvDirections.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDirections.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDirections.Location = new Point(80, 310);
            dgvDirections.MultiSelect = false;
            dgvDirections.Name = "dgvDirections";
            dgvDirections.ReadOnly = true;
            dgvDirections.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDirections.Size = new Size(790, 180);
            dgvDirections.TabIndex = 14;
            dgvDirections.CellClick += dgvDirections_CellClick;
            // 
            // DirectionsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 600);
            Controls.Add(dgvDirections);
            Controls.Add(btnClose);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(cmbEducationLevel);
            Controls.Add(lblEducationLevel);
            Controls.Add(txtProfile);
            Controls.Add(lblProfile);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(txtCode);
            Controls.Add(lblCode);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "DirectionsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Направления подготовки";
            Load += DirectionsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDirections).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblCode;
        private TextBox txtCode;
        private Label lblName;
        private TextBox txtName;
        private Label lblProfile;
        private TextBox txtProfile;
        private Label lblEducationLevel;
        private ComboBox cmbEducationLevel;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private Button btnClose;
        private DataGridView dgvDirections;
    }
}