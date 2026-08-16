using System.Drawing;
using System.Windows.Forms;
using ScottPlot.WinForms;

namespace Smart.Timetable
{
    partial class ExamRecordsViewForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblExamType;
        private ComboBox cmbExamTypeFilter;
        private Label lblSetNumber;
        private ComboBox cmbSetNumberFilter;
        private Button btnApplyFilter;
        private Button btnDeleteRecord;
        private Button btnClose;
        private DataGridView dgvRecords;
        private FormsPlot chartResults;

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
            lblExamType = new Label();
            cmbExamTypeFilter = new ComboBox();
            lblSetNumber = new Label();
            cmbSetNumberFilter = new ComboBox();
            btnApplyFilter = new Button();
            btnDeleteRecord = new Button();
            btnClose = new Button();
            dgvRecords = new DataGridView();
            chartResults = new FormsPlot();
            ((System.ComponentModel.ISupportInitialize)dgvRecords).BeginInit();
            SuspendLayout();
            // 
            // lblExamType
            // 
            lblExamType.AutoSize = true;
            lblExamType.ForeColor = Color.FromArgb(170, 170, 175);
            lblExamType.Location = new Point(20, 20);
            lblExamType.Name = "lblExamType";
            lblExamType.Size = new Size(70, 19);
            lblExamType.TabIndex = 0;
            lblExamType.Text = "Exam Type";
            // 
            // cmbExamTypeFilter
            // 
            cmbExamTypeFilter.BackColor = Color.FromArgb(44, 44, 46);
            cmbExamTypeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExamTypeFilter.ForeColor = Color.White;
            cmbExamTypeFilter.FormattingEnabled = true;
            cmbExamTypeFilter.Items.AddRange(new object[] { "All Exam Types" });
            cmbExamTypeFilter.Items.AddRange(ExamRecordOptions.ExamTypes);
            cmbExamTypeFilter.Location = new Point(20, 44);
            cmbExamTypeFilter.Name = "cmbExamTypeFilter";
            cmbExamTypeFilter.Size = new Size(260, 25);
            cmbExamTypeFilter.TabIndex = 1;
            // 
            // lblSetNumber
            // 
            lblSetNumber.AutoSize = true;
            lblSetNumber.ForeColor = Color.FromArgb(170, 170, 175);
            lblSetNumber.Location = new Point(300, 20);
            lblSetNumber.Name = "lblSetNumber";
            lblSetNumber.Size = new Size(73, 19);
            lblSetNumber.TabIndex = 2;
            lblSetNumber.Text = "Set Number";
            // 
            // cmbSetNumberFilter
            // 
            cmbSetNumberFilter.BackColor = Color.FromArgb(44, 44, 46);
            cmbSetNumberFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSetNumberFilter.ForeColor = Color.White;
            cmbSetNumberFilter.FormattingEnabled = true;
            cmbSetNumberFilter.Items.AddRange(new object[] { "All Sets" });
            cmbSetNumberFilter.Items.AddRange(ExamRecordOptions.SetNumbers);
            cmbSetNumberFilter.Location = new Point(300, 44);
            cmbSetNumberFilter.Name = "cmbSetNumberFilter";
            cmbSetNumberFilter.Size = new Size(220, 25);
            cmbSetNumberFilter.TabIndex = 3;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnApplyFilter.BackColor = Color.FromArgb(0, 122, 255);
            btnApplyFilter.FlatAppearance.BorderSize = 0;
            btnApplyFilter.FlatStyle = FlatStyle.Flat;
            btnApplyFilter.ForeColor = Color.White;
            btnApplyFilter.Location = new Point(540, 42);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(120, 32);
            btnApplyFilter.TabIndex = 4;
            btnApplyFilter.Text = "Apply Filter";
            btnApplyFilter.UseVisualStyleBackColor = false;
            btnApplyFilter.Click += BtnApplyFilter_Click;
            // 
            // btnDeleteRecord
            // 
            btnDeleteRecord.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteRecord.BackColor = Color.FromArgb(180, 40, 40);
            btnDeleteRecord.FlatAppearance.BorderSize = 0;
            btnDeleteRecord.FlatStyle = FlatStyle.Flat;
            btnDeleteRecord.ForeColor = Color.White;
            btnDeleteRecord.Location = new Point(670, 42);
            btnDeleteRecord.Name = "btnDeleteRecord";
            btnDeleteRecord.Size = new Size(120, 32);
            btnDeleteRecord.TabIndex = 5;
            btnDeleteRecord.Text = "Remove Selected";
            btnDeleteRecord.UseVisualStyleBackColor = false;
            btnDeleteRecord.Click += BtnDeleteRecord_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(44, 44, 46);
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(800, 42);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(95, 32);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // dgvRecords
            // 
            dgvRecords.AllowUserToAddRows = false;
            dgvRecords.AllowUserToDeleteRows = false;
            dgvRecords.AllowUserToResizeRows = false;
            dgvRecords.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecords.BackgroundColor = Color.FromArgb(18, 18, 18);
            dgvRecords.BorderStyle = BorderStyle.None;
            dgvRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecords.EnableHeadersVisualStyles = false;
            dgvRecords.GridColor = Color.FromArgb(35, 35, 35);
            dgvRecords.Location = new Point(20, 90);
            dgvRecords.MultiSelect = false;
            dgvRecords.Name = "dgvRecords";
            dgvRecords.ReadOnly = true;
            dgvRecords.RowHeadersVisible = false;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.Size = new Size(885, 300);
            dgvRecords.TabIndex = 7;
            dgvRecords.CellDoubleClick += DgvRecords_CellDoubleClick;
            // 
            // chartResults
            // 
            chartResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartResults.BackColor = Color.FromArgb(18, 18, 18);
            chartResults.DisplayScale = 1F;
            chartResults.Location = new Point(20, 410);
            chartResults.Name = "chartResults";
            chartResults.Size = new Size(885, 360);
            chartResults.TabIndex = 8;
            // 
            // ExamRecordsViewForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 28, 30);
            CancelButton = btnClose;
            ClientSize = new Size(940, 820);
            Controls.Add(chartResults);
            Controls.Add(dgvRecords);
            Controls.Add(btnClose);
            Controls.Add(btnDeleteRecord);
            Controls.Add(btnApplyFilter);
            Controls.Add(cmbSetNumberFilter);
            Controls.Add(lblSetNumber);
            Controls.Add(cmbExamTypeFilter);
            Controls.Add(lblExamType);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            MinimumSize = new Size(940, 700);
            Name = "ExamRecordsViewForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Exam Records Viewer";
            Resize += ExamRecordsViewForm_Resize;
            ((System.ComponentModel.ISupportInitialize)dgvRecords).EndInit();
            ResumeLayout(false);
            PerformLayout();

            dgvRecords.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 18, 18);
            dgvRecords.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(150, 150, 150);
            dgvRecords.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvRecords.DefaultCellStyle.BackColor = Color.FromArgb(24, 24, 24);
            dgvRecords.DefaultCellStyle.ForeColor = Color.White;
            dgvRecords.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 255);
            dgvRecords.DefaultCellStyle.SelectionForeColor = Color.White;
            cmbExamTypeFilter.SelectedIndex = 0;
            cmbSetNumberFilter.SelectedIndex = 0;
        }
    }
}
