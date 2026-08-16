using System;
using System.Globalization;
using System.Windows.Forms;

namespace Smart.Timetable
{
    public partial class ExamRetryTrackerForm : Form
    {
        private ExamRecordRepository? _repository;
        private ExamRecord? _editingRecord;

        public ExamRetryTrackerForm()
        {
            InitializeComponent();
            PopulateOptionLists();
            ApplyDefaultSelections();
        }

        public ExamRetryTrackerForm(ExamRecordRepository repository, ExamRecord? editingRecord = null)
            : this()
        {
            _repository = repository;
            _editingRecord = editingRecord;
            LoadEditingValues();
        }

        private void PopulateOptionLists()
        {
            cmbSetNumber.Items.Clear();
            cmbSetNumber.Items.AddRange(ExamRecordOptions.SetNumbers);

            cmbExamType.Items.Clear();
            cmbExamType.Items.AddRange(ExamRecordOptions.ExamTypes);

            cmbAttemptNumber.Items.Clear();
            foreach (int attemptNumber in ExamRecordOptions.AttemptNumbers)
            {
                cmbAttemptNumber.Items.Add(attemptNumber);
            }
        }

        private void ApplyDefaultSelections()
        {
            if (cmbSetNumber.Items.Count > 0) cmbSetNumber.SelectedIndex = 0;
            if (cmbExamType.Items.Count > 0) cmbExamType.SelectedIndex = 0;
            if (cmbAttemptNumber.Items.Count > 0) cmbAttemptNumber.SelectedIndex = 0;
        }

        private void LoadEditingValues()
        {
            if (_editingRecord == null)
            {
                return;
            }

            Text = "Edit Exam Retry";
            btnSave.Text = "Update";
            cmbSetNumber.SelectedItem = _editingRecord.SetNumber;
            cmbExamType.SelectedItem = _editingRecord.ExamType;
            cmbAttemptNumber.SelectedItem = _editingRecord.AttemptNumber;
            txtTotalQuestions.Text = _editingRecord.TotalQuestions.ToString(CultureInfo.CurrentCulture);
            txtTotalAnswered.Text = _editingRecord.TotalAnswered.ToString(CultureInfo.CurrentCulture);
            txtTotalMissed.Text = _editingRecord.TotalMissed.ToString(CultureInfo.CurrentCulture);
            txtTotalCorrect.Text = _editingRecord.TotalCorrect.ToString(CultureInfo.CurrentCulture);
        }

        private void SaveRecord(object? sender, EventArgs e)
        {
            if (_repository == null)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            if (cmbExamType.SelectedItem is null || cmbAttemptNumber.SelectedItem is null || cmbSetNumber.SelectedItem is null)
            {
                MessageBox.Show("Please fill exam type, attempt number, and set number.", "Missing Details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryParseInt(txtTotalQuestions.Text, out int totalQuestions) ||
                !TryParseInt(txtTotalAnswered.Text, out int totalAnswered) ||
                !TryParseInt(txtTotalMissed.Text, out int totalMissed) ||
                !TryParseInt(txtTotalCorrect.Text, out int totalCorrect))
            {
                MessageBox.Show("Please enter valid whole numbers for question statistics.", "Invalid Statistics", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (totalQuestions <= 0 || totalAnswered < 0 || totalMissed < 0 || totalCorrect < 0 || totalAnswered > totalQuestions || totalMissed > totalQuestions || totalCorrect > totalAnswered)
            {
                MessageBox.Show("Please check totals: questions must be > 0, answered and missed must be between 0 and total questions, and correct cannot exceed answered.", "Invalid Statistics", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var record = new ExamRecord
            {
                Id = _editingRecord?.Id ?? Guid.NewGuid(),
                ExamType = cmbExamType.SelectedItem.ToString() ?? string.Empty,
                AttemptNumber = (int)cmbAttemptNumber.SelectedItem,
                SetNumber = cmbSetNumber.SelectedItem.ToString() ?? string.Empty,
                TotalQuestions = totalQuestions,
                TotalAnswered = totalAnswered,
                TotalMissed = totalMissed,
                TotalCorrect = totalCorrect,
                RecordedOn = _editingRecord?.RecordedOn ?? DateTime.Now
            };

            bool saved = _editingRecord == null ? _repository.AddRecord(record) : _repository.UpdateRecord(record);
            if (!saved)
            {
                MessageBox.Show("Could not save exam record. Please try again.", "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private static bool TryParseInt(string input, out int result)
        {
            return int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out result)
                || int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
        }
    }
}
