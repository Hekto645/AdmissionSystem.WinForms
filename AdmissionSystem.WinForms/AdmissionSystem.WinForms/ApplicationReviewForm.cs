using System;
using System.Windows.Forms;
using AdmissionSystem.WinForms.Data;
using AdmissionSystem.WinForms.Models;

namespace AdmissionSystem.WinForms
{
    public partial class ApplicationReviewForm : Form
    {
        private readonly long applicationId;

        public ApplicationReviewForm(long applicationId)
        {
            InitializeComponent();
            this.applicationId = applicationId;
        }

        private void ApplicationReviewForm_Load(object sender, EventArgs e)
        {
            FillStatuses();
            LoadApplicationDetails();
        }

        private void FillStatuses()
        {
            cmbNewStatus.Items.Clear();
            cmbNewStatus.Items.Add("ПОДАНО");
            cmbNewStatus.Items.Add("ГОТОВО");
            cmbNewStatus.Items.Add("В_ДОРАБОТКУ");
            cmbNewStatus.SelectedIndex = 0;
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
                lblApplicantNameValue.Text = "-";
                lblEducationLevelValue.Text = details.EducationLevelName;
                lblCurrentStatusValue.Text = details.Status;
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

                cmbNewStatus.SelectedItem = details.Status;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявления:\n" + ex.Message);
            }
        }

        private void btnOpenPdf_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Открытие PDF пока не реализовано");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbNewStatus.SelectedItem == null)
            {
                MessageBox.Show("Выберите новый статус.");
                return;
            }

            try
            {
                ApplicationRepository repo = new ApplicationRepository();
                repo.UpdateApplicationStatus(
                    applicationId,
                    cmbNewStatus.SelectedItem.ToString()!,
                    txtComment.Text.Trim()
                );

                MessageBox.Show("Статус успешно обновлён.");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения:\n" + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}