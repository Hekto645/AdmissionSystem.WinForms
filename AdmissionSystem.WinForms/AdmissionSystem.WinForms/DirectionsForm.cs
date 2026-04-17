using AdmissionSystem.WinForms.Data;
using AdmissionSystem.WinForms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace AdmissionSystem.WinForms
{
    public partial class DirectionsForm : Form
    {
        private List<EducationLevel> educationLevels = new();
        private List<Direction> directions = new();
        private long selectedDirectionId = 0;

        public DirectionsForm()
        {
            InitializeComponent();
        }

        private void DirectionsForm_Load(object sender, EventArgs e)
        {
            LoadEducationLevels();
            LoadDirections();
        }

        private void LoadEducationLevels()
        {
            try
            {
                EducationLevelRepository repo = new EducationLevelRepository();
                educationLevels = repo.GetAll();

                cmbEducationLevel.DataSource = null;
                cmbEducationLevel.DataSource = educationLevels;
                cmbEducationLevel.DisplayMember = "Name";
                cmbEducationLevel.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки уровней:\n" + ex.Message);
            }
        }

        private void LoadDirections()
        {
            try
            {
                DirectionRepository repo = new DirectionRepository();
                directions = repo.GetAll();

                var data = directions.Select(d => new
                {
                    d.Id,
                    d.Code,
                    d.Name,
                    d.Profile,
                    EducationLevelName = educationLevels
                        .FirstOrDefault(x => x.Id == d.EducationLevelId)?.Name ?? ""
                }).ToList();

                dgvDirections.DataSource = null;
                dgvDirections.DataSource = data;

                if (dgvDirections.Columns["Id"] != null)
                    dgvDirections.Columns["Id"].Visible = false;

                if (dgvDirections.Columns["Code"] != null)
                    dgvDirections.Columns["Code"].HeaderText = "Код";

                if (dgvDirections.Columns["Name"] != null)
                    dgvDirections.Columns["Name"].HeaderText = "Наименование";

                if (dgvDirections.Columns["Profile"] != null)
                    dgvDirections.Columns["Profile"].HeaderText = "Профиль";

                if (dgvDirections.Columns["EducationLevelName"] != null)
                    dgvDirections.Columns["EducationLevelName"].HeaderText = "Уровень";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки направлений:\n" + ex.Message);
            }
        }

        private void ClearFields()
        {
            selectedDirectionId = 0;
            txtCode.Clear();
            txtName.Clear();
            txtProfile.Clear();

            if (cmbEducationLevel.Items.Count > 0)
                cmbEducationLevel.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbEducationLevel.SelectedItem is not EducationLevel level)
            {
                MessageBox.Show("Выберите уровень.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCode.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Заполните код и наименование.");
                return;
            }

            try
            {
                Direction direction = new Direction
                {
                    Code = txtCode.Text.Trim(),
                    Name = txtName.Text.Trim(),
                    Profile = txtProfile.Text.Trim(),
                    EducationLevelId = level.Id
                };

                DirectionRepository repo = new DirectionRepository();
                repo.Add(direction);

                MessageBox.Show("Направление добавлено.");
                LoadDirections();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления:\n" + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedDirectionId == 0)
            {
                MessageBox.Show("Выберите направление в таблице.");
                return;
            }

            if (cmbEducationLevel.SelectedItem is not EducationLevel level)
            {
                MessageBox.Show("Выберите уровень.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCode.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Заполните код и наименование.");
                return;
            }

            try
            {
                Direction direction = new Direction
                {
                    Id = selectedDirectionId,
                    Code = txtCode.Text.Trim(),
                    Name = txtName.Text.Trim(),
                    Profile = txtProfile.Text.Trim(),
                    EducationLevelId = level.Id
                };

                DirectionRepository repo = new DirectionRepository();
                repo.Update(direction);

                MessageBox.Show("Направление изменено.");
                LoadDirections();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения:\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedDirectionId == 0)
            {
                MessageBox.Show("Выберите направление в таблице.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Удалить выбранное направление?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                DirectionRepository repo = new DirectionRepository();
                repo.Delete(selectedDirectionId);

                MessageBox.Show("Направление удалено.");
                LoadDirections();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления:\n" + ex.Message);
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

        private void dgvDirections_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDirections.CurrentRow == null)
                return;

            selectedDirectionId = Convert.ToInt64(dgvDirections.CurrentRow.Cells["Id"].Value);

            Direction? direction = directions.FirstOrDefault(x => x.Id == selectedDirectionId);
            if (direction == null)
                return;

            txtCode.Text = direction.Code;
            txtName.Text = direction.Name;
            txtProfile.Text = direction.Profile;

            for (int i = 0; i < educationLevels.Count; i++)
            {
                if (educationLevels[i].Id == direction.EducationLevelId)
                {
                    cmbEducationLevel.SelectedIndex = i;
                    break;
                }
            }
        }
    }
}