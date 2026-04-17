using AdmissionSystem.WinForms.Data;
using AdmissionSystem.WinForms.Models;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Windows.Forms;

namespace AdmissionSystem.WinForms
{
    public partial class EducationLevelsForm : Form
    {
        private List<EducationLevel> educationLevels = new();
        private long selectedLevelId = 0;

        public EducationLevelsForm()
        {
            InitializeComponent();
        }

        private void EducationLevelsForm_Load(object sender, EventArgs e)
        {
            LoadEducationLevels();
        }

        private void LoadEducationLevels()
        {
            try
            {
                EducationLevelRepository repo = new EducationLevelRepository();
                educationLevels = repo.GetAll();

                dgvEducationLevels.DataSource = null;
                dgvEducationLevels.DataSource = educationLevels;

                if (dgvEducationLevels.Columns["Id"] != null)
                    dgvEducationLevels.Columns["Id"].Visible = false;

                if (dgvEducationLevels.Columns["Name"] != null)
                    dgvEducationLevels.Columns["Name"].HeaderText = "Наименование";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки уровней образования:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            selectedLevelId = 0;
            txtLevelName.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtLevelName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Введите наименование уровня.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                EducationLevelRepository repo = new EducationLevelRepository();
                repo.Add(name);

                MessageBox.Show(
                    "Уровень образования добавлен.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadEducationLevels();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка добавления:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedLevelId == 0)
            {
                MessageBox.Show(
                    "Выберите уровень в таблице.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string name = txtLevelName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Введите наименование уровня.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                EducationLevelRepository repo = new EducationLevelRepository();
                repo.Update(selectedLevelId, name);

                MessageBox.Show(
                    "Уровень образования изменён.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadEducationLevels();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка изменения:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedLevelId == 0)
            {
                MessageBox.Show(
                    "Выберите уровень в таблице.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Удалить выбранный уровень образования?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                EducationLevelRepository repo = new EducationLevelRepository();
                repo.Delete(selectedLevelId);

                MessageBox.Show(
                    "Уровень образования удалён.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadEducationLevels();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка удаления:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvEducationLevels_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvEducationLevels.CurrentRow == null)
                return;

            selectedLevelId = Convert.ToInt64(dgvEducationLevels.CurrentRow.Cells["Id"].Value);
            txtLevelName.Text = dgvEducationLevels.CurrentRow.Cells["Name"].Value?.ToString() ?? "";
        }
    }
}