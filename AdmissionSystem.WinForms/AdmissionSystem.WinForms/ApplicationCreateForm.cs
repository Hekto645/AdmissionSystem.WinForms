using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using AdmissionSystem.WinForms.Data;
using AdmissionSystem.WinForms.Models;

namespace AdmissionSystem.WinForms
{
    public partial class ApplicationCreateForm : Form
    {
        private List<Direction> directions = new();
        private List<(string Subject, decimal Score)> results = new();

        public ApplicationCreateForm()
        {
            InitializeComponent();
        }

        private void ApplicationCreateForm_Load(object sender, EventArgs e)
        {
            LoadEducationLevels();
            LoadSubjects();
        }

        private void LoadEducationLevels()
        {
            EducationLevelRepository repo = new EducationLevelRepository();
            var levels = repo.GetAll();

            cmbEducationLevel.DataSource = levels;
            cmbEducationLevel.DisplayMember = "Name";
            cmbEducationLevel.ValueMember = "Id";
        }

        private void LoadSubjects()
        {
            cmbSubject.Items.Clear();
            cmbSubject.Items.AddRange(new string[]
            {
                "Русский язык",
                "Математика",
                "Информатика",
                "Физика",
                "Обществознание"
            });

            if (cmbSubject.Items.Count > 0)
                cmbSubject.SelectedIndex = 0;
        }

        private void cmbEducationLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEducationLevel.SelectedValue == null)
                return;

            if (!(cmbEducationLevel.SelectedValue is long levelId))
                return;

            DirectionRepository repo = new DirectionRepository();
            directions = repo.GetByEducationLevel(levelId);

            clbDirections.Items.Clear();

            foreach (var d in directions)
            {
                string text = string.IsNullOrWhiteSpace(d.Profile)
                    ? $"{d.Code} {d.Name}"
                    : $"{d.Code} {d.Name} ({d.Profile})";

                clbDirections.Items.Add(text);
            }
        }

        private void clbDirections_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            int checkedCount = clbDirections.CheckedItems.Count;

            if (e.NewValue == CheckState.Checked)
                checkedCount++;
            else if (e.NewValue == CheckState.Unchecked)
                checkedCount--;

            if (checkedCount > 5)
            {
                MessageBox.Show("Можно выбрать максимум 5 направлений");
                e.NewValue = CheckState.Unchecked;
            }
        }

        private void btnAddResult_Click(object sender, EventArgs e)
        {
            if (cmbSubject.SelectedItem == null)
                return;

            if (!decimal.TryParse(txtScore.Text.Trim(), out decimal score))
            {
                MessageBox.Show("Введите корректный балл");
                return;
            }

            if (score > 100)
            {
                MessageBox.Show("Балл не может быть больше 100");
                return;
            }

            string subject = cmbSubject.SelectedItem.ToString()!;
            results.Add((subject, score));

            dgvResults.DataSource = null;
            dgvResults.DataSource = results
                .Select(x => new { Предмет = x.Subject, Балл = x.Score })
                .ToList();

            txtScore.Clear();
        }

        private void btnBrowseDocument_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "PDF files (*.pdf)|*.pdf";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtDocumentPath.Text = dialog.FileName;
            }
        }

        private void btnSubmitApplication_Click(object sender, EventArgs e)
        {
            if (cmbEducationLevel.SelectedValue == null)
            {
                MessageBox.Show("Выберите уровень образования");
                return;
            }

            if (clbDirections.CheckedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одно направление");
                return;
            }

            if (clbDirections.CheckedItems.Count > 5)
            {
                MessageBox.Show("Можно выбрать максимум 5 направлений");
                return;
            }

            if (results.Count == 0)
            {
                MessageBox.Show("Добавьте результаты");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDocumentPath.Text))
            {
                MessageBox.Show("Выберите PDF документ");
                return;
            }

            try
            {
                long levelId = (long)cmbEducationLevel.SelectedValue;

                var selectedDirections = new List<(long directionId, int priorityNo)>();

                for (int i = 0; i < clbDirections.CheckedIndices.Count; i++)
                {
                    int index = clbDirections.CheckedIndices[i];
                    selectedDirections.Add((directions[index].Id, i + 1));
                }

                List<(string scoreType, string? subjectName, decimal scoreValue)> resultsForDb =
                    results.Select(r => ("EGE", (string?)r.Subject, r.Score)).ToList();

                string fileName = Path.GetFileName(txtDocumentPath.Text);
                string filePath = txtDocumentPath.Text;

                ApplicationRepository repo = new ApplicationRepository();

                repo.CreateApplication(
                    applicationNumber: "APP-" + DateTime.Now.Ticks,
                    applicantId: Session.UserId,
                    educationLevelId: levelId,
                    assignedStaffId: null,
                    directions: selectedDirections,
                    results: resultsForDb,
                    fileName: fileName,
                    filePath: filePath
                );

                MessageBox.Show("Заявление успешно подано");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка:\n" + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clbDirections.ClearSelected();
            txtScore.Clear();
            txtDocumentPath.Clear();
            results.Clear();

            dgvResults.DataSource = null;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}