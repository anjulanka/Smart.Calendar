using System;
using System.Drawing;
using System.Windows.Forms;

namespace Smart.Timetable
{
    partial class ExamRetryTrackerForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblSet;
        private ComboBox cmbSetNumber;
        private Label lblExamType;
        private ComboBox cmbExamType;
        private Label lblAttempt;
        private ComboBox cmbAttemptNumber;
        private Label lblTotalQuestions;
        private TextBox txtTotalQuestions;
        private Label lblTotalAnswered;
        private TextBox txtTotalAnswered;
        private Label lblTotalMissed;
        private TextBox txtTotalMissed;
        private Label lblTotalCorrect;
        private TextBox txtTotalCorrect;
        private Button btnSave;
        private Button btnCancel;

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
            lblSet = new Label();
            cmbSetNumber = new ComboBox();
            lblExamType = new Label();
            cmbExamType = new ComboBox();
            lblAttempt = new Label();
            cmbAttemptNumber = new ComboBox();
            lblTotalQuestions = new Label();
            txtTotalQuestions = new TextBox();
            lblTotalAnswered = new Label();
            txtTotalAnswered = new TextBox();
            lblTotalMissed = new Label();
            txtTotalMissed = new TextBox();
            lblTotalCorrect = new Label();
            txtTotalCorrect = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblSet
            // 
            lblSet.AutoSize = true;
            lblSet.ForeColor = Color.FromArgb(170, 170, 175);
            lblSet.Location = new Point(24, 25);
            lblSet.Name = "lblSet";
            lblSet.Size = new Size(115, 19);
            lblSet.TabIndex = 0;
            lblSet.Text = "Exam Set Number";
            // 
            // cmbSetNumber
            // 
            cmbSetNumber.BackColor = Color.FromArgb(44, 44, 46);
            cmbSetNumber.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSetNumber.ForeColor = Color.White;
            cmbSetNumber.FormattingEnabled = true;
            cmbSetNumber.Location = new Point(24, 50);
            cmbSetNumber.Name = "cmbSetNumber";
            cmbSetNumber.Size = new Size(360, 25);
            cmbSetNumber.TabIndex = 1;
            // 
            // lblExamType
            // 
            lblExamType.AutoSize = true;
            lblExamType.ForeColor = Color.FromArgb(170, 170, 175);
            lblExamType.Location = new Point(24, 95);
            lblExamType.Name = "lblExamType";
            lblExamType.Size = new Size(70, 19);
            lblExamType.TabIndex = 2;
            lblExamType.Text = "Exam Type";
            // 
            // cmbExamType
            // 
            cmbExamType.BackColor = Color.FromArgb(44, 44, 46);
            cmbExamType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExamType.ForeColor = Color.White;
            cmbExamType.FormattingEnabled = true;
            cmbExamType.Location = new Point(24, 120);
            cmbExamType.Name = "cmbExamType";
            cmbExamType.Size = new Size(360, 25);
            cmbExamType.TabIndex = 3;
            // 
            // lblAttempt
            // 
            lblAttempt.AutoSize = true;
            lblAttempt.ForeColor = Color.FromArgb(170, 170, 175);
            lblAttempt.Location = new Point(24, 165);
            lblAttempt.Name = "lblAttempt";
            lblAttempt.Size = new Size(104, 19);
            lblAttempt.TabIndex = 4;
            lblAttempt.Text = "Attempt Number";
            // 
            // cmbAttemptNumber
            // 
            cmbAttemptNumber.BackColor = Color.FromArgb(44, 44, 46);
            cmbAttemptNumber.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAttemptNumber.ForeColor = Color.White;
            cmbAttemptNumber.FormattingEnabled = true;
            cmbAttemptNumber.Location = new Point(24, 190);
            cmbAttemptNumber.Name = "cmbAttemptNumber";
            cmbAttemptNumber.Size = new Size(360, 25);
            cmbAttemptNumber.TabIndex = 5;
            // 
            // lblTotalQuestions
            // 
            lblTotalQuestions.AutoSize = true;
            lblTotalQuestions.ForeColor = Color.FromArgb(170, 170, 175);
            lblTotalQuestions.Location = new Point(24, 235);
            lblTotalQuestions.Name = "lblTotalQuestions";
            lblTotalQuestions.Size = new Size(98, 19);
            lblTotalQuestions.TabIndex = 6;
            lblTotalQuestions.Text = "Total Questions";
            // 
            // txtTotalQuestions
            // 
            txtTotalQuestions.BackColor = Color.FromArgb(44, 44, 46);
            txtTotalQuestions.BorderStyle = BorderStyle.FixedSingle;
            txtTotalQuestions.ForeColor = Color.White;
            txtTotalQuestions.Location = new Point(24, 260);
            txtTotalQuestions.Name = "txtTotalQuestions";
            txtTotalQuestions.Size = new Size(360, 25);
            txtTotalQuestions.TabIndex = 7;
            // 
            // lblTotalAnswered
            // 
            lblTotalAnswered.AutoSize = true;
            lblTotalAnswered.ForeColor = Color.FromArgb(170, 170, 175);
            lblTotalAnswered.Location = new Point(24, 300);
            lblTotalAnswered.Name = "lblTotalAnswered";
            lblTotalAnswered.Size = new Size(93, 19);
            lblTotalAnswered.TabIndex = 8;
            lblTotalAnswered.Text = "Total Answered";
            // 
            // txtTotalAnswered
            // 
            txtTotalAnswered.BackColor = Color.FromArgb(44, 44, 46);
            txtTotalAnswered.BorderStyle = BorderStyle.FixedSingle;
            txtTotalAnswered.ForeColor = Color.White;
            txtTotalAnswered.Location = new Point(24, 325);
            txtTotalAnswered.Name = "txtTotalAnswered";
            txtTotalAnswered.Size = new Size(360, 25);
            txtTotalAnswered.TabIndex = 9;
            // 
            // lblTotalMissed
            // 
            lblTotalMissed.AutoSize = true;
            lblTotalMissed.ForeColor = Color.FromArgb(170, 170, 175);
            lblTotalMissed.Location = new Point(24, 365);
            lblTotalMissed.Name = "lblTotalMissed";
            lblTotalMissed.Size = new Size(81, 19);
            lblTotalMissed.TabIndex = 10;
            lblTotalMissed.Text = "Total Missed";
            // 
            // txtTotalMissed
            // 
            txtTotalMissed.BackColor = Color.FromArgb(44, 44, 46);
            txtTotalMissed.BorderStyle = BorderStyle.FixedSingle;
            txtTotalMissed.ForeColor = Color.White;
            txtTotalMissed.Location = new Point(24, 390);
            txtTotalMissed.Name = "txtTotalMissed";
            txtTotalMissed.Size = new Size(360, 25);
            txtTotalMissed.TabIndex = 11;
            // 
            // lblTotalCorrect
            // 
            lblTotalCorrect.AutoSize = true;
            lblTotalCorrect.ForeColor = Color.FromArgb(170, 170, 175);
            lblTotalCorrect.Location = new Point(24, 430);
            lblTotalCorrect.Name = "lblTotalCorrect";
            lblTotalCorrect.Size = new Size(81, 19);
            lblTotalCorrect.TabIndex = 12;
            lblTotalCorrect.Text = "Total Correct";
            // 
            // txtTotalCorrect
            // 
            txtTotalCorrect.BackColor = Color.FromArgb(44, 44, 46);
            txtTotalCorrect.BorderStyle = BorderStyle.FixedSingle;
            txtTotalCorrect.ForeColor = Color.White;
            txtTotalCorrect.Location = new Point(24, 455);
            txtTotalCorrect.Name = "txtTotalCorrect";
            txtTotalCorrect.Size = new Size(360, 25);
            txtTotalCorrect.TabIndex = 13;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 122, 255);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(184, 500);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(95, 34);
            btnSave.TabIndex = 14;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += SaveRecord;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(44, 44, 46);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(289, 500);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 34);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // ExamRetryTrackerForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 28, 30);
            CancelButton = btnCancel;
            ClientSize = new Size(430, 560);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtTotalCorrect);
            Controls.Add(lblTotalCorrect);
            Controls.Add(txtTotalMissed);
            Controls.Add(lblTotalMissed);
            Controls.Add(txtTotalAnswered);
            Controls.Add(lblTotalAnswered);
            Controls.Add(txtTotalQuestions);
            Controls.Add(lblTotalQuestions);
            Controls.Add(cmbAttemptNumber);
            Controls.Add(lblAttempt);
            Controls.Add(cmbExamType);
            Controls.Add(lblExamType);
            Controls.Add(cmbSetNumber);
            Controls.Add(lblSet);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ExamRetryTrackerForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Exam Retry Tracker";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
