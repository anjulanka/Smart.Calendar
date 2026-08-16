using System.Drawing;
using System.Windows.Forms;

namespace Smart.Timetable
{
    partial class EventDialogForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblDesc;
        private TextBox txtDescription;
        private Label lblDay;
        private ComboBox cmbDayOfWeek;
        private Label lblTime;
        private DateTimePicker dtpTimePicker;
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
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblDesc = new Label();
            txtDescription = new TextBox();
            lblDay = new Label();
            cmbDayOfWeek = new ComboBox();
            lblTime = new Label();
            dtpTimePicker = new DateTimePicker();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.ForeColor = Color.FromArgb(170, 170, 175);
            lblTitle.Location = new Point(24, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(112, 19);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Activity / Class Title";
            // 
            // txtTitle
            // 
            txtTitle.BackColor = Color.FromArgb(44, 44, 46);
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.ForeColor = Color.White;
            txtTitle.Location = new Point(24, 45);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(336, 25);
            txtTitle.TabIndex = 1;
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.ForeColor = Color.FromArgb(170, 170, 175);
            lblDesc.Location = new Point(24, 90);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(122, 19);
            lblDesc.TabIndex = 2;
            lblDesc.Text = "Details / Description";
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.FromArgb(44, 44, 46);
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.ForeColor = Color.White;
            txtDescription.Location = new Point(24, 115);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(336, 60);
            txtDescription.TabIndex = 3;
            // 
            // lblDay
            // 
            lblDay.AutoSize = true;
            lblDay.ForeColor = Color.FromArgb(170, 170, 175);
            lblDay.Location = new Point(24, 195);
            lblDay.Name = "lblDay";
            lblDay.Size = new Size(109, 19);
            lblDay.TabIndex = 4;
            lblDay.Text = "Day of the Week";
            // 
            // cmbDayOfWeek
            // 
            cmbDayOfWeek.BackColor = Color.FromArgb(44, 44, 46);
            cmbDayOfWeek.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDayOfWeek.ForeColor = Color.White;
            cmbDayOfWeek.FormattingEnabled = true;
            cmbDayOfWeek.Items.AddRange(new object[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });
            cmbDayOfWeek.Location = new Point(24, 220);
            cmbDayOfWeek.Name = "cmbDayOfWeek";
            cmbDayOfWeek.Size = new Size(336, 25);
            cmbDayOfWeek.TabIndex = 5;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.ForeColor = Color.FromArgb(170, 170, 175);
            lblTime.Location = new Point(24, 260);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(65, 19);
            lblTime.TabIndex = 6;
            lblTime.Text = "Start Time";
            // 
            // dtpTimePicker
            // 
            dtpTimePicker.CustomFormat = "hh:mm tt";
            dtpTimePicker.Format = DateTimePickerFormat.Custom;
            dtpTimePicker.Location = new Point(24, 285);
            dtpTimePicker.Name = "dtpTimePicker";
            dtpTimePicker.ShowUpDown = true;
            dtpTimePicker.Size = new Size(336, 25);
            dtpTimePicker.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 122, 255);
            btnSave.DialogResult = DialogResult.OK;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(160, 330);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(95, 34);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(44, 44, 46);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(265, 330);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 34);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // EventDialogForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 28, 30);
            CancelButton = btnCancel;
            ClientSize = new Size(400, 420);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(dtpTimePicker);
            Controls.Add(lblTime);
            Controls.Add(cmbDayOfWeek);
            Controls.Add(lblDay);
            Controls.Add(txtDescription);
            Controls.Add(lblDesc);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EventDialogForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "EventDialogForm";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
