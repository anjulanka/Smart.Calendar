using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ScottPlot.WinForms;
using DrawingPoint = System.Drawing.Point;
using DrawingSize = System.Drawing.Size;

namespace Smart.Timetable
{
    public partial class ExamRecordsViewForm : Form
    {
        private ExamRecordRepository? _repository;

        public ExamRecordsViewForm()
        {
            InitializeComponent();
            ApplyResponsiveLayout();
        }

        public ExamRecordsViewForm(ExamRecordRepository repository)
            : this()
        {
            _repository = repository;
            LoadRecords();
        }

        private void ExamRecordsViewForm_Resize(object? sender, EventArgs e)
        {
            ApplyResponsiveLayout();
        }

        private void BtnApplyFilter_Click(object? sender, EventArgs e)
        {
            LoadRecords();
        }

        private void BtnDeleteRecord_Click(object? sender, EventArgs e)
        {
            DeleteSelectedRecord();
        }

        private void DgvRecords_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditSelectedRecord();
            }
        }

        private void ApplyResponsiveLayout()
        {
            const int sideMargin = 20;
            const int topY = 90;
            const int bottomMargin = 20;
            const int verticalSpacing = 20;

            int width = Math.Max(300, ClientSize.Width - (sideMargin * 2));
            int availableHeight = Math.Max(320, ClientSize.Height - topY - bottomMargin);
            int gridHeight = Math.Max(170, (int)(availableHeight * 0.42));
            int chartTop = topY + gridHeight + verticalSpacing;
            int chartHeight = Math.Max(150, ClientSize.Height - chartTop - bottomMargin);

            dgvRecords.Width = width;
            dgvRecords.Height = gridHeight;

            chartResults.Location = new DrawingPoint(sideMargin, chartTop);
            chartResults.Width = width;
            chartResults.Height = chartHeight;
        }

        private void LoadRecords()
        {
            if (_repository == null)
            {
                return;
            }

            string selectedExamType = cmbExamTypeFilter.SelectedItem?.ToString() ?? "All Exam Types";
            string selectedSetNumber = cmbSetNumberFilter.SelectedItem?.ToString() ?? "All Sets";

            string? examType = selectedExamType == "All Exam Types" ? null : selectedExamType;
            string? setNumber = selectedSetNumber == "All Sets" ? null : selectedSetNumber;

            List<ExamRecord> records = _repository.GetFilteredRecords(examType, setNumber);

            dgvRecords.DataSource = records
                .Select(r => new
                {
                    Id = r.Id,
                    Date = r.RecordedOn.ToString("yyyy-MM-dd HH:mm"),
                    ExamType = r.ExamType,
                    Set = r.SetNumber,
                    Attempt = r.AttemptNumber,
                    Result = r.Result,
                    TotalQuestions = r.TotalQuestions,
                    TotalAnswered = r.TotalAnswered,
                    TotalMissed = r.TotalMissed,
                    TotalCorrect = r.TotalCorrect
                })
                .ToList();

            if (dgvRecords.Columns["Id"] != null)
            {
                dgvRecords.Columns["Id"].Visible = false;
            }

            if (dgvRecords.Columns["ExamType"] != null)
            {
                dgvRecords.Columns["ExamType"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            if (dgvRecords.Columns["Result"] != null)
            {
                dgvRecords.Columns["Result"].DefaultCellStyle.Format = "0.##";
            }

            if (dgvRecords.Columns["Date"] != null)
            {
                dgvRecords.Columns["Date"].Width = 135;
            }

            if (dgvRecords.Columns["Set"] != null) dgvRecords.Columns["Set"].Width = 60;
            if (dgvRecords.Columns["Attempt"] != null) dgvRecords.Columns["Attempt"].Width = 65;
            if (dgvRecords.Columns["Result"] != null) dgvRecords.Columns["Result"].Width = 70;
            if (dgvRecords.Columns["TotalQuestions"] != null) dgvRecords.Columns["TotalQuestions"].Width = 90;
            if (dgvRecords.Columns["TotalAnswered"] != null) dgvRecords.Columns["TotalAnswered"].Width = 90;
            if (dgvRecords.Columns["TotalMissed"] != null) dgvRecords.Columns["TotalMissed"].Width = 85;
            if (dgvRecords.Columns["TotalCorrect"] != null) dgvRecords.Columns["TotalCorrect"].Width = 90;

            UpdateChart(records);
        }

        private void UpdateChart(List<ExamRecord> records)
        {
            try
            {
                chartResults.Plot.Clear();

                if (records.Count == 0)
                {
                    chartResults.Plot.Title("No records to plot");
                    chartResults.Refresh();
                    return;
                }

                List<ExamRecord> orderedRecords = records
                    .OrderBy(x => x.RecordedOn)
                    .ThenBy(x => x.ExamType)
                    .ThenBy(x => x.SetNumber)
                    .ThenBy(x => x.AttemptNumber)
                    .ToList();

                double[] xs = Enumerable.Range(0, orderedRecords.Count).Select(x => (double)x).ToArray();
                double[] ys = orderedRecords.Select(x => (double)x.Result).ToArray();
                string[] labels = orderedRecords.Select(x => $"{x.SetNumber}-A{x.AttemptNumber}").ToArray();

                var line = chartResults.Plot.Add.Scatter(xs, ys);
                line.LineWidth = 2;
                line.MarkerSize = 8;
                line.Color = new ScottPlot.Color(0, 122, 255);
                line.LegendText = "Result %";

                for (int i = 0; i < orderedRecords.Count; i++)
                {
                    ExamRecord record = orderedRecords[i];
                    var label = chartResults.Plot.Add.Text($"{record.Result:0.##}%", xs[i], ys[i] + 3);
                    label.Alignment = ScottPlot.Alignment.MiddleCenter;
                    label.FontSize = 9;
                    label.FontColor = new ScottPlot.Color(200, 200, 200);
                }

                chartResults.Plot.Title("Exam Attempt Progress");
                chartResults.Plot.XLabel("Set - Attempt");
                chartResults.Plot.YLabel("Result (%)");

                chartResults.Plot.Axes.Bottom.TickLabelStyle.FontSize = 11;
                chartResults.Plot.Axes.Bottom.TickLabelStyle.ForeColor = new ScottPlot.Color(255, 255, 255);
                chartResults.Plot.Axes.Left.TickLabelStyle.FontSize = 11;
                chartResults.Plot.Axes.Left.TickLabelStyle.ForeColor = new ScottPlot.Color(255, 255, 255);

                chartResults.Plot.Axes.Bottom.Label.FontSize = 12;
                chartResults.Plot.Axes.Bottom.Label.ForeColor = new ScottPlot.Color(255, 255, 255);
                chartResults.Plot.Axes.Left.Label.FontSize = 12;
                chartResults.Plot.Axes.Left.Label.ForeColor = new ScottPlot.Color(255, 255, 255);

                chartResults.Plot.Axes.Bottom.Range.Min = -0.5;
                chartResults.Plot.Axes.Bottom.Range.Max = Math.Max(xs.Length - 0.5, 1);
                chartResults.Plot.Axes.Left.Range.Min = 0;
                chartResults.Plot.Axes.Left.Range.Max = 110;

                ScottPlot.Tick[] ticks = Enumerable.Range(0, labels.Length)
                    .Select(i => new ScottPlot.Tick((double)i, labels[i]))
                    .ToArray();
                chartResults.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);

                chartResults.Plot.Legend.IsVisible = true;
                chartResults.Plot.Legend.Alignment = ScottPlot.Alignment.UpperLeft;
                chartResults.Plot.Legend.BackgroundColor = new ScottPlot.Color(40, 40, 40);
                chartResults.Plot.Legend.FontSize = 11;

                chartResults.Tag = orderedRecords;

                chartResults.Refresh();
            }
            catch (Exception ex)
            {
                chartResults.Plot.Clear();
                chartResults.Plot.Title($"Chart error: {ex.GetType().Name}");
                chartResults.Refresh();
            }
        }

        private void EditSelectedRecord()
        {
            if (_repository == null)
            {
                return;
            }

            Guid? selectedId = GetSelectedRecordId();
            if (!selectedId.HasValue)
            {
                return;
            }

            ExamRecord? record = _repository.GetById(selectedId.Value);
            if (record == null)
            {
                LoadRecords();
                return;
            }

            using var editDialog = new ExamRetryTrackerForm(_repository, record);
            if (editDialog.ShowDialog(this) == DialogResult.OK)
            {
                LoadRecords();
            }
        }

        private void DeleteSelectedRecord()
        {
            if (_repository == null)
            {
                return;
            }

            Guid? selectedId = GetSelectedRecordId();
            if (!selectedId.HasValue)
            {
                MessageBox.Show("Please select a record to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Remove the selected exam record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            if (!_repository.DeleteRecord(selectedId.Value))
            {
                MessageBox.Show("Could not remove the selected record.", "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadRecords();
        }

        private Guid? GetSelectedRecordId()
        {
            if (dgvRecords.SelectedRows.Count > 0)
            {
                return (Guid)dgvRecords.SelectedRows[0].Cells["Id"].Value;
            }

            if (dgvRecords.CurrentRow != null)
            {
                return (Guid)dgvRecords.CurrentRow.Cells["Id"].Value;
            }

            return null;
        }
    }
}
