using System;
using System.Windows.Forms;
using AdmissionSystem.WinForms.Data;
using AdmissionSystem.WinForms.Models;

namespace AdmissionSystem.WinForms
{
    public partial class ApplicationViewForm : Form
    {
        private readonly long applicationId;

        public ApplicationViewForm(long applicationId)
        {
            InitializeComponent();
            this.applicationId = applicationId;
        }

        private void ApplicationViewForm_Load(object sender, EventArgs e)
        {
            LoadApplicationDetails();
        }

        private void LoadApplicationDetails()
        {
            try
            {
                ApplicationRepository repo = new ApplicationRepository();
                ApplicationDetails? details = repo.GetApplicationDetailsById(applicationId);

                if (details == null)
                {
                    MessageBox.Show("Заявление не найдено.");
                    Close();
                    return;
                }

                lblApplicationNumberValue.Text = details.ApplicationNumber;
                lblSubmittedAtValue.Text = details.SubmittedAt.ToString("dd.MM.yyyy HH:mm");
                lblEducationLevelValue.Text = details.EducationLevelName;
                lblStatusValue.Text = details.Status;
                txtComment.Text = details.CommentText;
                lblDocumentValue.Text = details.DocumentFileName;

                lstDirections.Items.Clear();
                foreach (var dir in details.Directions)
                    lstDirections.Items.Add(dir);

                dgvResults.DataSource = null;
                dgvResults.DataSource = details.Results;

                if (dgvResults.Columns["SubjectName"] != null)
                    dgvResults.Columns["SubjectName"].HeaderText = "Предмет";

                if (dgvResults.Columns["ScoreValue"] != null)
                    dgvResults.Columns["ScoreValue"].HeaderText = "Балл";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявления:\n" + ex.Message);
            }
        }

        private void btnPrintPdf_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Печать PDF пока не реализована");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}