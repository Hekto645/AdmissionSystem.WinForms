using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace AdmissionSystem.WinForms
{
    partial class ApplicationViewForm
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
            lblSubmittedAtCaption = new Label();
            lblSubmittedAtValue = new Label();
            lblEducationLevelCaption = new Label();
            lblEducationLevelValue = new Label();
            lblStatusCaption = new Label();
            lblStatusValue = new Label();
            lblCommentCaption = new Label();
            txtComment = new TextBox();
            lblDirections = new Label();
            lstDirections = new ListBox();
            lblResults = new Label();
            dgvResults = new DataGridView();
            lblDocumentCaption = new Label();
            lblDocumentValue = new Label();
            btnPrintPdf = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(280, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(240, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Просмотр заявления";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblApplicationNumberCaption
            // 
            lblApplicationNumberCaption.AutoSize = true;
            lblApplicationNumberCaption.Location = new Point(40, 80);
            lblApplicationNumberCaption.Name = "lblApplicationNumberCaption";
            lblApplicationNumberCaption.Size = new Size(113, 15);
            lblApplicationNumberCaption.TabIndex = 1;
            lblApplicationNumberCaption.Text = "Номер заявления:";
            // 
            // lblApplicationNumberValue
            // 
            lblApplicationNumberValue.AutoSize = true;
            lblApplicationNumberValue.Location = new Point(200, 80);
            lblApplicationNumberValue.Name = "lblApplicationNumberValue";
            lblApplicationNumberValue.Size = new Size(90, 15);
            lblApplicationNumberValue.TabIndex = 2;
            lblApplicationNumberValue.Text = "APP-2025-0001";
            // 
            // lblSubmittedAtCaption
            // 
            lblSubmittedAtCaption.AutoSize = true;
            lblSubmittedAtCaption.Location = new Point(40, 115);
            lblSubmittedAtCaption.Name = "lblSubmittedAtCaption";
            lblSubmittedAtCaption.Size = new Size(78, 15);
            lblSubmittedAtCaption.TabIndex = 3;
            lblSubmittedAtCaption.Text = "Дата подачи:";
            // 
            // lblSubmittedAtValue
            // 
            lblSubmittedAtValue.AutoSize = true;
            lblSubmittedAtValue.Location = new Point(200, 115);
            lblSubmittedAtValue.Name = "lblSubmittedAtValue";
            lblSubmittedAtValue.Size = new Size(101, 15);
            lblSubmittedAtValue.TabIndex = 4;
            lblSubmittedAtValue.Text = "20.06.2025 10:30";
            // 
            // lblEducationLevelCaption
            // 
            lblEducationLevelCaption.AutoSize = true;
            lblEducationLevelCaption.Location = new Point(40, 150);
            lblEducationLevelCaption.Name = "lblEducationLevelCaption";
            lblEducationLevelCaption.Size = new Size(127, 15);
            lblEducationLevelCaption.TabIndex = 5;
            lblEducationLevelCaption.Text = "Уровень образования:";
            // 
            // lblEducationLevelValue
            // 
            lblEducationLevelValue.AutoSize = true;
            lblEducationLevelValue.Location = new Point(200, 150);
            lblEducationLevelValue.Name = "lblEducationLevelValue";
            lblEducationLevelValue.Size = new Size(79, 15);
            lblEducationLevelValue.TabIndex = 6;
            lblEducationLevelValue.Text = "Бакалавриат";
            // 
            // lblStatusCaption
            // 
            lblStatusCaption.AutoSize = true;
            lblStatusCaption.Location = new Point(40, 185);
            lblStatusCaption.Name = "lblStatusCaption";
            lblStatusCaption.Size = new Size(44, 15);
            lblStatusCaption.TabIndex = 7;
            lblStatusCaption.Text = "Статус:";
            // 
            // lblStatusValue
            // 
            lblStatusValue.AutoSize = true;
            lblStatusValue.Location = new Point(200, 185);
            lblStatusValue.Name = "lblStatusValue";
            lblStatusValue.Size = new Size(53, 15);
            lblStatusValue.TabIndex = 8;
            lblStatusValue.Text = "ПОДАНО";
            // 
            // lblCommentCaption
            // 
            lblCommentCaption.AutoSize = true;
            lblCommentCaption.Location = new Point(40, 220);
            lblCommentCaption.Name = "lblCommentCaption";
            lblCommentCaption.Size = new Size(81, 15);
            lblCommentCaption.TabIndex = 9;
            lblCommentCaption.Text = "Комментарий:";
            // 
            // txtComment
            // 
            txtComment.Location = new Point(200, 220);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.ReadOnly = true;
            txtComment.Size = new Size(520, 55);
            txtComment.TabIndex = 10;
            // 
            // lblDirections
            // 
            lblDirections.AutoSize = true;
            lblDirections.Location = new Point(40, 295);
            lblDirections.Name = "lblDirections";
            lblDirections.Size = new Size(138, 15);
            lblDirections.TabIndex = 11;
            lblDirections.Text = "Выбранные направления";
            // 
            // lstDirections
            // 
            lstDirections.FormattingEnabled = true;
            lstDirections.ItemHeight = 15;
            lstDirections.Location = new Point(40, 325);
            lstDirections.Name = "lstDirections";
            lstDirections.Size = new Size(320, 109);
            lstDirections.TabIndex = 12;
            // 
            // lblResults
            // 
            lblResults.AutoSize = true;
            lblResults.Location = new Point(40, 455);
            lblResults.Name = "lblResults";
            lblResults.Size = new Size(64, 15);
            lblResults.TabIndex = 13;
            lblResults.Text = "Результаты";
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Location = new Point(40, 485);
            dgvResults.MultiSelect = false;
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.Size = new Size(700, 110);
            dgvResults.TabIndex = 14;
            // 
            // lblDocumentCaption
            // 
            lblDocumentCaption.AutoSize = true;
            lblDocumentCaption.Location = new Point(400, 325);
            lblDocumentCaption.Name = "lblDocumentCaption";
            lblDocumentCaption.Size = new Size(64, 15);
            lblDocumentCaption.TabIndex = 15;
            lblDocumentCaption.Text = "Документ:";
            // 
            // lblDocumentValue
            // 
            lblDocumentValue.AutoSize = true;
            lblDocumentValue.Location = new Point(500, 325);
            lblDocumentValue.Name = "lblDocumentValue";
            lblDocumentValue.Size = new Size(73, 15);
            lblDocumentValue.TabIndex = 16;
            lblDocumentValue.Text = "attestat.pdf";
            // 
            // btnPrintPdf
            // 
            btnPrintPdf.Location = new Point(470, 150);
            btnPrintPdf.Name = "btnPrintPdf";
            btnPrintPdf.Size = new Size(120, 35);
            btnPrintPdf.TabIndex = 17;
            btnPrintPdf.Text = "Печать PDF";
            btnPrintPdf.UseVisualStyleBackColor = true;
            btnPrintPdf.Click += btnPrintPdf_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(610, 150);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 35);
            btnClose.TabIndex = 18;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ApplicationViewForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 650);
            Controls.Add(btnClose);
            Controls.Add(btnPrintPdf);
            Controls.Add(lblDocumentValue);
            Controls.Add(lblDocumentCaption);
            Controls.Add(dgvResults);
            Controls.Add(lblResults);
            Controls.Add(lstDirections);
            Controls.Add(lblDirections);
            Controls.Add(txtComment);
            Controls.Add(lblCommentCaption);
            Controls.Add(lblStatusValue);
            Controls.Add(lblStatusCaption);
            Controls.Add(lblEducationLevelValue);
            Controls.Add(lblEducationLevelCaption);
            Controls.Add(lblSubmittedAtValue);
            Controls.Add(lblSubmittedAtCaption);
            Controls.Add(lblApplicationNumberValue);
            Controls.Add(lblApplicationNumberCaption);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ApplicationViewForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Просмотр заявления";
            Load += ApplicationViewForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblApplicationNumberCaption;
        private Label lblApplicationNumberValue;
        private Label lblSubmittedAtCaption;
        private Label lblSubmittedAtValue;
        private Label lblEducationLevelCaption;
        private Label lblEducationLevelValue;
        private Label lblStatusCaption;
        private Label lblStatusValue;
        private Label lblCommentCaption;
        private TextBox txtComment;
        private Label lblDirections;
        private ListBox lstDirections;
        private Label lblResults;
        private DataGridView dgvResults;
        private Label lblDocumentCaption;
        private Label lblDocumentValue;
        private Button btnPrintPdf;
        private Button btnClose;
    }
}