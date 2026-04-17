using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AdmissionSystem.WinForms.Data;
using AdmissionSystem.WinForms.Models;

namespace AdmissionSystem.WinForms
{
    public partial class ApplicantMainForm : Form
    {
        private long applicantId = 1; // временно

        public ApplicantMainForm()
        {
            InitializeComponent();
        }

        private void ApplicantMainForm_Load(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void LoadApplications()
        {
            try
            {
                ApplicationRepository repo = new ApplicationRepository();
                List<ApplicationListItem> list = repo.GetApplicationsByApplicantId(applicantId);

                dgvApplications.DataSource = null;
                dgvApplications.DataSource = list;

                if (dgvApplications.Columns["Id"] != null)
                    dgvApplications.Columns["Id"].Visible = false;

                if (dgvApplications.Columns["ApplicationNumber"] != null)
                    dgvApplications.Columns["ApplicationNumber"].HeaderText = "Номер";

                if (dgvApplications.Columns["EducationLevelName"] != null)
                    dgvApplications.Columns["EducationLevelName"].HeaderText = "Уровень";

                if (dgvApplications.Columns["Status"] != null)
                    dgvApplications.Columns["Status"].HeaderText = "Статус";

                if (dgvApplications.Columns["CommentText"] != null)
                    dgvApplications.Columns["CommentText"].HeaderText = "Комментарий";

                if (dgvApplications.Columns["SubmittedAt"] != null)
                {
                    dgvApplications.Columns["SubmittedAt"].HeaderText = "Дата";
                    dgvApplications.Columns["SubmittedAt"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка:\n" + ex.Message);
            }
        }

        private void btnCreateApplication_Click(object sender, EventArgs e)
        {
            new ApplicationCreateForm().Show();
        }

        private void btnMyApplications_Click(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            Close();
        }

        private void btnOpenApplication_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow == null)
            {
                MessageBox.Show("Выберите заявление");
                return;
            }

            long applicationId = Convert.ToInt64(dgvApplications.CurrentRow.Cells["Id"].Value);

            ApplicationViewForm form = new ApplicationViewForm(applicationId);
            form.ShowDialog();
        }

        private void btnPrintPdf_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Печать PDF пока не реализована");
        }
    }
}