using System;
using System.Windows.Forms;

namespace Smart.Timetable
{
    public partial class EventDialogForm : Form
    {
        public CalendarEvent EventResult { get; private set; }

        public EventDialogForm(CalendarEvent existingEvent = null)
        {
            InitializeComponent();

            if (existingEvent != null)
            {
                EventResult = existingEvent;
                txtTitle.Text = existingEvent.Title;
                txtDescription.Text = existingEvent.Description;
                cmbDayOfWeek.SelectedItem = existingEvent.StartTime.DayOfWeek.ToString();
                dtpTimePicker.Value = existingEvent.StartTime;
                Text = "Edit Timetable Activity";
            }
            else
            {
                EventResult = new CalendarEvent();
                cmbDayOfWeek.SelectedIndex = 0;
                dtpTimePicker.Value = DateTime.Today.AddHours(9);
                Text = "New Timetable Activity";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please give this activity a title.", "Title Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            DayOfWeek day = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), cmbDayOfWeek.SelectedItem!.ToString()!);
            DateTime targetDate = DateTime.Today;
            while (targetDate.DayOfWeek != day)
            {
                targetDate = targetDate.AddDays(1);
            }

            EventResult.Title = txtTitle.Text;
            EventResult.Description = txtDescription.Text;
            EventResult.StartTime = new DateTime(targetDate.Year, targetDate.Month, targetDate.Day, dtpTimePicker.Value.Hour, dtpTimePicker.Value.Minute, 0);
            EventResult.IsReminderTriggered = false;
        }
    }
}
