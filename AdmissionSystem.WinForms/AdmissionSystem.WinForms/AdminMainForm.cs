using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using AdmissionSystem.WinForms.Data;
using AdmissionSystem.WinForms.Models;

namespace AdmissionSystem.WinForms
{
    public partial class AdminMainForm : Form
    {
        private List<ApplicationListItem> allApplications = new();

        public AdminMainForm()
        {
            InitializeComponent();
        }

        private void AdminMainForm_Load(object sender, EventArgs e)
        {
            FillStatusFilter();
            LoadApplications();
        }

        private void FillStatusFilter()
        {
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add("Все");
            cmbStatusFilter.Items.Add("ПОДАНО");
            cmbStatusFilter.Items.Add("ГОТОВО");
            cmbStatusFilter.Items.Add("В_ДОРАБОТКУ");
            cmbStatusFilter.SelectedIndex = 0;
        }

        private void LoadApplications()
        {
            try
            {
                ApplicationRepository repo = new ApplicationRepository();
                allApplications = repo.GetAllApplications();

                dgvApplications.DataSource = null;
                dgvApplications.DataSource = allApplications;

                ConfigureGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки заявлений:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureGrid()
        {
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

        private void ApplyFilters()
        {
            IEnumerable<ApplicationListItem> filtered = allApplications;

            string searchText = txtSearchNumber.Text.Trim();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filtered = filtered.Where(x =>
                    x.ApplicationNumber.Contains(searchText, StringComparison.OrdinalIgnoreCase));
            }

            if (cmbStatusFilter.SelectedItem != null &&
                cmbStatusFilter.SelectedItem.ToString() != "Все")
            {
                string selectedStatus = cmbStatusFilter.SelectedItem.ToString()!;
                filtered = filtered.Where(x => x.Status == selectedStatus);
            }

            dgvApplications.DataSource = null;
            dgvApplications.DataSource = filtered.ToList();
            ConfigureGrid();
        }

        private void btnAllApplications_Click(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void btnDirections_Click(object sender, EventArgs e)
        {
            new DirectionsForm().ShowDialog();
        }

        private void btnEducationLevels_Click(object sender, EventArgs e)
        {
            new EducationLevelsForm().ShowDialog();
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnOpenApplication_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow == null)
            {
                MessageBox.Show(
                    "Выберите заявление",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            long applicationId = Convert.ToInt64(dgvApplications.CurrentRow.Cells["Id"].Value);

            ApplicationReviewForm form = new ApplicationReviewForm(applicationId);
            form.ShowDialog();

            LoadApplications();
        }

        private void btnChangeStatus_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow == null)
            {
                MessageBox.Show(
                    "Выберите заявление",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            long applicationId = Convert.ToInt64(dgvApplications.CurrentRow.Cells["Id"].Value);

            ApplicationReviewForm form = new ApplicationReviewForm(applicationId);
            form.ShowDialog();

            LoadApplications();
        }
    }
}