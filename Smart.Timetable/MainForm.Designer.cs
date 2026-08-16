namespace Smart.Timetable
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            lblHeaderTitle = new Label();
            btnCreateEvent = new Button();
            btnDeleteEvent = new Button();
            btnExamRetryTracker = new Button();
            btnViewExamRecords = new Button();
            panelMainArea = new Panel();
            panelWeeklyGrid = new Panel();
            dgvEvents = new DataGridView();
            lblCurrentWeekRange = new Label();
            Panel panelNavigationHeader = new Panel();
            Panel panelTableWrapper = new Panel();
            panelSidebar.SuspendLayout();
            panelMainArea.SuspendLayout();
            panelNavigationHeader.SuspendLayout();
            panelTableWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEvents).BeginInit();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(25, 25, 25);
            panelSidebar.Controls.Add(btnViewExamRecords);
            panelSidebar.Controls.Add(btnExamRetryTracker);
            panelSidebar.Controls.Add(btnDeleteEvent);
            panelSidebar.Controls.Add(btnCreateEvent);
            panelSidebar.Controls.Add(lblHeaderTitle);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(200, 654);
            panelSidebar.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(20, 25);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(133, 25);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Timetable Desk";
            // 
            // btnCreateEvent
            // 
            btnCreateEvent.BackColor = Color.FromArgb(35, 35, 35);
            btnCreateEvent.FlatAppearance.BorderSize = 0;
            btnCreateEvent.FlatStyle = FlatStyle.Flat;
            btnCreateEvent.ForeColor = Color.FromArgb(230, 230, 230);
            btnCreateEvent.Location = new Point(15, 80);
            btnCreateEvent.Name = "btnCreateEvent";
            btnCreateEvent.Size = new Size(170, 38);
            btnCreateEvent.TabIndex = 1;
            btnCreateEvent.Text = " ➕  Add Activity";
            btnCreateEvent.TextAlign = ContentAlignment.MiddleLeft;
            btnCreateEvent.UseVisualStyleBackColor = false;
            // 
            // btnDeleteEvent
            // 
            btnDeleteEvent.BackColor = Color.FromArgb(35, 35, 35);
            btnDeleteEvent.FlatAppearance.BorderSize = 0;
            btnDeleteEvent.FlatStyle = FlatStyle.Flat;
            btnDeleteEvent.ForeColor = Color.FromArgb(230, 230, 230);
            btnDeleteEvent.Location = new Point(15, 128);
            btnDeleteEvent.Name = "btnDeleteEvent";
            btnDeleteEvent.Size = new Size(170, 38);
            btnDeleteEvent.TabIndex = 2;
            btnDeleteEvent.Text = " ❌  Remove Selected";
            btnDeleteEvent.TextAlign = ContentAlignment.MiddleLeft;
            btnDeleteEvent.UseVisualStyleBackColor = false;
            // 
            // btnExamRetryTracker
            // 
            btnExamRetryTracker.BackColor = Color.FromArgb(35, 35, 35);
            btnExamRetryTracker.FlatAppearance.BorderSize = 0;
            btnExamRetryTracker.FlatStyle = FlatStyle.Flat;
            btnExamRetryTracker.ForeColor = Color.FromArgb(230, 230, 230);
            btnExamRetryTracker.Location = new Point(15, 176);
            btnExamRetryTracker.Name = "btnExamRetryTracker";
            btnExamRetryTracker.Size = new Size(170, 38);
            btnExamRetryTracker.TabIndex = 3;
            btnExamRetryTracker.Text = " 📝  Exam Retry Tracker";
            btnExamRetryTracker.TextAlign = ContentAlignment.MiddleLeft;
            btnExamRetryTracker.UseVisualStyleBackColor = false;
            // 
            // btnViewExamRecords
            // 
            btnViewExamRecords.BackColor = Color.FromArgb(35, 35, 35);
            btnViewExamRecords.FlatAppearance.BorderSize = 0;
            btnViewExamRecords.FlatStyle = FlatStyle.Flat;
            btnViewExamRecords.ForeColor = Color.FromArgb(230, 230, 230);
            btnViewExamRecords.Location = new Point(15, 224);
            btnViewExamRecords.Name = "btnViewExamRecords";
            btnViewExamRecords.Size = new Size(170, 38);
            btnViewExamRecords.TabIndex = 4;
            btnViewExamRecords.Text = " 📊  View Exam Records";
            btnViewExamRecords.TextAlign = ContentAlignment.MiddleLeft;
            btnViewExamRecords.UseVisualStyleBackColor = false;
            // 
            // panelMainArea
            // 
            panelMainArea.Controls.Add(panelTableWrapper);
            panelMainArea.Controls.Add(panelWeeklyGrid);
            panelMainArea.Controls.Add(panelNavigationHeader);
            panelMainArea.Dock = DockStyle.Fill;
            panelMainArea.Location = new Point(200, 0);
            panelMainArea.Name = "panelMainArea";
            panelMainArea.Padding = new Padding(20);
            panelMainArea.Size = new Size(1191, 654);
            panelMainArea.TabIndex = 1;
            // 
            // panelWeeklyGrid
            // 
            panelWeeklyGrid.Dock = DockStyle.Top;
            panelWeeklyGrid.Location = new Point(20, 65);
            panelWeeklyGrid.Name = "panelWeeklyGrid";
            panelWeeklyGrid.Padding = new Padding(0, 10, 0, 10);
            panelWeeklyGrid.Size = new Size(1151, 360);
            panelWeeklyGrid.TabIndex = 1;
            // 
            // dgvEvents
            // 
            dgvEvents.AllowUserToAddRows = false;
            dgvEvents.AllowUserToResizeRows = false;
            dgvEvents.BackgroundColor = Color.FromArgb(18, 18, 18);
            dgvEvents.BorderStyle = BorderStyle.None;
            dgvEvents.ColumnHeadersHeight = 35;
            dgvEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEvents.Dock = DockStyle.Fill;
            dgvEvents.EnableHeadersVisualStyles = false;
            dgvEvents.GridColor = Color.FromArgb(35, 35, 35);
            dgvEvents.Location = new Point(0, 10);
            dgvEvents.MultiSelect = false;
            dgvEvents.Name = "dgvEvents";
            dgvEvents.ReadOnly = true;
            dgvEvents.RowHeadersVisible = false;
            dgvEvents.RowTemplate.Height = 38;
            dgvEvents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEvents.Size = new Size(1151, 199);
            dgvEvents.TabIndex = 0;
            dgvEvents.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 18, 18);
            dgvEvents.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(150, 150, 150);
            dgvEvents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvEvents.DefaultCellStyle.BackColor = Color.FromArgb(24, 24, 24);
            dgvEvents.DefaultCellStyle.ForeColor = Color.White;
            dgvEvents.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 255);
            dgvEvents.DefaultCellStyle.SelectionForeColor = Color.White;
            // 
            // lblCurrentWeekRange
            // 
            lblCurrentWeekRange.AutoSize = true;
            lblCurrentWeekRange.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCurrentWeekRange.ForeColor = Color.White;
            lblCurrentWeekRange.Location = new Point(0, 8);
            lblCurrentWeekRange.Name = "lblCurrentWeekRange";
            lblCurrentWeekRange.Size = new Size(314, 21);
            lblCurrentWeekRange.TabIndex = 0;
            lblCurrentWeekRange.Text = "Weekly Schedule Grid (Monday — Sunday)";
            // 
            // panelNavigationHeader
            // 
            panelNavigationHeader.Controls.Add(lblCurrentWeekRange);
            panelNavigationHeader.Dock = DockStyle.Top;
            panelNavigationHeader.Location = new Point(20, 20);
            panelNavigationHeader.Name = "panelNavigationHeader";
            panelNavigationHeader.Size = new Size(1151, 45);
            panelNavigationHeader.TabIndex = 0;
            // 
            // panelTableWrapper
            // 
            panelTableWrapper.Controls.Add(dgvEvents);
            panelTableWrapper.Dock = DockStyle.Fill;
            panelTableWrapper.Location = new Point(20, 425);
            panelTableWrapper.Name = "panelTableWrapper";
            panelTableWrapper.Padding = new Padding(0, 10, 0, 0);
            panelTableWrapper.Size = new Size(1151, 209);
            panelTableWrapper.TabIndex = 2;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 18);
            ClientSize = new Size(1391, 654);
            Controls.Add(panelMainArea);
            Controls.Add(panelSidebar);
            Font = new Font("Segoe UI WPC", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(1050, 550);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Smart.Timetable - 7 Day Activity Timetable";
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            panelMainArea.ResumeLayout(false);
            panelNavigationHeader.ResumeLayout(false);
            panelNavigationHeader.PerformLayout();
            panelTableWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEvents).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
