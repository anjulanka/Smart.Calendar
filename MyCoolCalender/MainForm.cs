using Windows.UI.Notifications;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Toolkit.Uwp.Notifications;


namespace Smart.Timetable
{
    public partial class MainForm : Form
    {
        private CalendarRepository _repo;
        private ExamRecordRepository _examRecordRepository;
        private System.Windows.Forms.Timer _pollingTimer;
        private NotifyIcon _trayIcon;

        private Button btnCreateEvent;
        private Button btnDeleteEvent;
        private Button btnExamRetryTracker;
        private Button btnViewExamRecords;
        private Label lblHeaderTitle;
        private DataGridView dgvEvents;
        private Panel panelSidebar;
        private Panel panelMainArea;

        // Timetable Layout Blocks
        private Panel panelWeeklyGrid;
        private Label lblCurrentWeekRange;
        private List<Panel> _dayPanels = new List<Panel>();
        private CalendarData _cachedData = new CalendarData();

        // Change this path to your shared UNC network path (e.g. @"\\YourPC\SharedCalendar\timetable.json")
        private readonly string _sharedJsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "timetable.json");
        private readonly string _examRecordsJsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "exam-records.json");
        private readonly string _iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "timetable.ico");

        // Full 7-day week array for mapping school, homework, sports, and weekend activities
        private readonly DayOfWeek[] FullWeekDays = new DayOfWeek[] {
        DayOfWeek.Monday,
        DayOfWeek.Tuesday,
        DayOfWeek.Wednesday,
        DayOfWeek.Thursday,
        DayOfWeek.Friday,
        DayOfWeek.Saturday,
        DayOfWeek.Sunday
    };

        public MainForm()
        {
            InitializeComponent();
            Icon = LoadApplicationIcon();
            InitializeWeeklyGridColumns();

            if (IsInDesignMode())
            {
                return;
            }

            InitializeCalendarEngine();
            SetupUiEventHandlers();
            RefreshUiData();
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode || (Site?.DesignMode ?? false);
        }

        private Icon LoadApplicationIcon()
        {
            return File.Exists(_iconPath) ? new Icon(_iconPath) : SystemIcons.Application;
        }

        private void InitializeModernDashboard()
        {
            this.Size = new Size(1300, 680); // Widened to scale beautifully across all 7 days
            this.MinimumSize = new Size(1050, 550);
            this.Text = "Smart.Timetable - 7 Day Activity Timetable";
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.Font = new Font("Segoe UI WPC", 10F, FontStyle.Regular);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Icon = LoadApplicationIcon();

            // 1. Sidebar Control Panel Frame
            panelSidebar = new Panel { Dock = DockStyle.Left, Width = 200, BackColor = Color.FromArgb(25, 25, 25) };

            lblHeaderTitle = new Label
            {
                Text = "Timetable Desk",
                Location = new Point(20, 25),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };

            btnCreateEvent = new Button
            {
                Text = " ➕  Add Activity",
                Location = new Point(15, 80),
                Size = new Size(170, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(35, 35, 35),
                ForeColor = Color.FromArgb(230, 230, 230),
                TextAlign = ContentAlignment.MiddleLeft
            };
            btnCreateEvent.FlatAppearance.BorderSize = 0;

            btnDeleteEvent = new Button
            {
                Text = " ❌  Remove Selected",
                Location = new Point(15, 128),
                Size = new Size(170, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(35, 35, 35),
                ForeColor = Color.FromArgb(230, 230, 230),
                TextAlign = ContentAlignment.MiddleLeft
            };
            btnDeleteEvent.FlatAppearance.BorderSize = 0;

            btnExamRetryTracker = new Button
            {
                Text = " 📝  Exam Retry Tracker",
                Location = new Point(15, 176),
                Size = new Size(170, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(35, 35, 35),
                ForeColor = Color.FromArgb(230, 230, 230),
                TextAlign = ContentAlignment.MiddleLeft
            };
            btnExamRetryTracker.FlatAppearance.BorderSize = 0;

            btnViewExamRecords = new Button
            {
                Text = " 📊  View Exam Records",
                Location = new Point(15, 224),
                Size = new Size(170, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(35, 35, 35),
                ForeColor = Color.FromArgb(230, 230, 230),
                TextAlign = ContentAlignment.MiddleLeft
            };
            btnViewExamRecords.FlatAppearance.BorderSize = 0;

            btnCreateEvent.MouseEnter += (s, e) => btnCreateEvent.BackColor = Color.FromArgb(45, 45, 45);
            btnCreateEvent.MouseLeave += (s, e) => btnCreateEvent.BackColor = Color.FromArgb(35, 35, 35);
            btnDeleteEvent.MouseEnter += (s, e) => btnDeleteEvent.BackColor = Color.FromArgb(180, 40, 40);
            btnDeleteEvent.MouseLeave += (s, e) => btnDeleteEvent.BackColor = Color.FromArgb(35, 35, 35);
            btnExamRetryTracker.MouseEnter += (s, e) => btnExamRetryTracker.BackColor = Color.FromArgb(45, 45, 45);
            btnExamRetryTracker.MouseLeave += (s, e) => btnExamRetryTracker.BackColor = Color.FromArgb(35, 35, 35);
            btnViewExamRecords.MouseEnter += (s, e) => btnViewExamRecords.BackColor = Color.FromArgb(45, 45, 45);
            btnViewExamRecords.MouseLeave += (s, e) => btnViewExamRecords.BackColor = Color.FromArgb(35, 35, 35);

            panelSidebar.Controls.AddRange(new Control[] { lblHeaderTitle, btnCreateEvent, btnDeleteEvent, btnExamRetryTracker, btnViewExamRecords });

            // 2. Main Canvas Layout Container
            panelMainArea = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

            Panel panelNavigationHeader = new Panel { Dock = DockStyle.Top, Height = 45 };
            lblCurrentWeekRange = new Label
            {
                Text = "Weekly Schedule Grid (Monday — Sunday)",
                Location = new Point(0, 8),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };
            panelNavigationHeader.Controls.Add(lblCurrentWeekRange);

            // 7-Day Matrix Board Panel
            panelWeeklyGrid = new Panel { Dock = DockStyle.Top, Height = 360, Padding = new Padding(0, 10, 0, 10) };
            InitializeWeeklyGridColumns();

            // Database Linear Log View Wrapper
            Panel panelTableWrapper = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };

            dgvEvents = new DataGridView
            {
                Dock = DockStyle.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                BackgroundColor = Color.FromArgb(18, 18, 18),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                GridColor = Color.FromArgb(35, 35, 35),
                EnableHeadersVisualStyles = false
            };

            dgvEvents.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 18, 18);
            dgvEvents.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(150, 150, 150);
            dgvEvents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvEvents.ColumnHeadersHeight = 35;

            dgvEvents.DefaultCellStyle.BackColor = Color.FromArgb(24, 24, 24);
            dgvEvents.DefaultCellStyle.ForeColor = Color.White;
            dgvEvents.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 255);
            dgvEvents.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvEvents.RowTemplate.Height = 38;

            panelTableWrapper.Controls.Add(dgvEvents);

            panelMainArea.Controls.AddRange(new Control[] { panelTableWrapper, panelWeeklyGrid, panelNavigationHeader });
            this.Controls.AddRange(new Control[] { panelMainArea, panelSidebar });
        }

        private void InitializeWeeklyGridColumns()
        {
            panelWeeklyGrid.Controls.Clear();
            _dayPanels.Clear();

            // Render all 7 Columns (Mon-Sun) across container width bounds dynamically
            for (int i = 0; i < 7; i++)
            {
                Panel dayColumn = new Panel
                {
                    BackColor = Color.FromArgb(26, 26, 26),
                    Padding = new Padding(8)
                };

                dayColumn.Width = (this.Width - 260) / 7;
                dayColumn.Location = new Point(i * (dayColumn.Width + 8), 10);
                dayColumn.Height = panelWeeklyGrid.Height - 20;
                dayColumn.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                dayColumn.AutoScroll = true;

                panelWeeklyGrid.Controls.Add(dayColumn);
                _dayPanels.Add(dayColumn);
            }
        }

        private void InitializeCalendarEngine()
        {
            _repo = new CalendarRepository(_sharedJsonPath);
            _examRecordRepository = new ExamRecordRepository(_examRecordsJsonPath);

            _trayIcon = new NotifyIcon
            {
                Icon = this.Icon ?? SystemIcons.Application,
                Text = "Studio Timetable Sync Engine",
                Visible = true
            };
            _trayIcon.DoubleClick += (s, e) => { this.Show(); this.WindowState = FormWindowState.Normal; };

            ContextMenuStrip trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add("Open Timetable", null, (s, e) => { this.Show(); this.WindowState = FormWindowState.Normal; });
            trayMenu.Items.Add("Shutdown Service", null, (s, e) => { _trayIcon.Visible = false; Application.Exit(); });
            _trayIcon.ContextMenuStrip = trayMenu;

            _pollingTimer = new System.Windows.Forms.Timer { Interval = 15000 }; // 15s scan cadence for real-time task triggers
            _pollingTimer.Tick += PollingTimer_Tick;
            _pollingTimer.Start();
        }
        private void SetupUiEventHandlers()
        {
            btnCreateEvent.MouseEnter += (s, e) => btnCreateEvent.BackColor = Color.FromArgb(45, 45, 45);
            btnCreateEvent.MouseLeave += (s, e) => btnCreateEvent.BackColor = Color.FromArgb(35, 35, 35);
            btnDeleteEvent.MouseEnter += (s, e) => btnDeleteEvent.BackColor = Color.FromArgb(180, 40, 40);
            btnDeleteEvent.MouseLeave += (s, e) => btnDeleteEvent.BackColor = Color.FromArgb(35, 35, 35);
            btnExamRetryTracker.MouseEnter += (s, e) => btnExamRetryTracker.BackColor = Color.FromArgb(45, 45, 45);
            btnExamRetryTracker.MouseLeave += (s, e) => btnExamRetryTracker.BackColor = Color.FromArgb(35, 35, 35);
            btnViewExamRecords.MouseEnter += (s, e) => btnViewExamRecords.BackColor = Color.FromArgb(45, 45, 45);
            btnViewExamRecords.MouseLeave += (s, e) => btnViewExamRecords.BackColor = Color.FromArgb(35, 35, 35);

            btnCreateEvent.Click += (s, e) =>
            {
                using (var dialog = new EventDialogForm())
                {
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        var data = _repo.LoadData();
                        data.Events.Add(dialog.EventResult);
                        if (_repo.SaveData(data)) RefreshUiData();
                    }
                }
            };

            btnDeleteEvent.Click += (s, e) =>
            {
                Guid? selectedId = GetSelectedEventId();
                if (!selectedId.HasValue) return;

                if (MessageBox.Show("Remove this activity allocation?", "Confirm Action", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    var data = _repo.LoadData();
                    var match = data.Events.FirstOrDefault(x => x.Id == selectedId.Value);
                    if (match != null)
                    {
                        data.Events.Remove(match);
                        if (_repo.SaveData(data)) RefreshUiData();
                    }
                }
            };

            dgvEvents.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                Guid selectedId = (Guid)dgvEvents.Rows[e.RowIndex].Cells["Id"].Value;
                ProcessEditAction(selectedId);
            };

            btnExamRetryTracker.Click += (s, e) =>
            {
                using (var examDialog = new ExamRetryTrackerForm(_examRecordRepository))
                {
                    examDialog.ShowDialog(this);
                }
            };

            btnViewExamRecords.Click += (s, e) =>
            {
                using (var recordsViewer = new ExamRecordsViewForm(_examRecordRepository))
                {
                    recordsViewer.ShowDialog(this);
                }
            };

            this.SizeChanged += (s, e) =>
            {
                InitializeWeeklyGridColumns();
                PopulateTimetableSlots();
            };
        }

        private void ProcessEditAction(Guid eventId)
        {
            var data = _repo.LoadData();
            var target = data.Events.FirstOrDefault(x => x.Id == eventId);
            if (target == null) { RefreshUiData(); return; }

            using (var dialog = new EventDialogForm(target))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    if (_repo.SaveData(data)) RefreshUiData();
                }
            }
        }

        private void PollingTimer_Tick(object sender, EventArgs e)
        {
            CalendarData data = _repo.LoadData();
            DateTime now = DateTime.Now;
            bool updated = false;

            foreach (var ev in data.Events)
            {
                // Match the activity if today's day of the week matches the scheduled activity day
                if (now.DayOfWeek == ev.StartTime.DayOfWeek)
                {
                    TimeSpan activityStartTime = ev.StartTime.TimeOfDay;
                    TimeSpan currentTime = now.TimeOfDay;

                    // Trigger toast notification right when the activity timeframe goes live
                    if (!ev.IsReminderTriggered && currentTime >= activityStartTime.Add(TimeSpan.FromMinutes(-5)) && currentTime <= activityStartTime)
                    {
                        // Define a clean, professional header block grouping for the system center
                        var toasetDetails = new ToastContentBuilder();

                        // Assign a distinct Header ID grouping so windows nests these cards together cleanly
                        toasetDetails.AddHeader("timetable_alerts", "TIMETABLE TRACKER", "action=viewTimetable");

                        toasetDetails.AddAppLogoOverride(new Uri(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "bell_icon.png")), ToastGenericAppLogoCrop.None);

                        toasetDetails.AddHeroImage(new Uri("file:///" + Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "hero.png")));

                        // Core payload body text fields
                        toasetDetails.AddText($"⚠️ {ev.Title}");
                        toasetDetails.AddText(string.IsNullOrWhiteSpace(ev.Description) ? "Your scheduled task block is starting now." : ev.Description);

                        // AUDIO CONFIGURATION OPTIONS:
                        // Option A: Use a built-in standard Windows system sound looping
                        toasetDetails.AddAudio(new Uri("ms-winsoundevent:Notification.Looping.Alarm2"), loop: false);


                        toasetDetails.Show();

                        ev.IsReminderTriggered = true;
                        updated = true;
                    }
                }

                // Automatically reset the triggered alarms at midnight for the next week cycle
                if (now.Hour == 0 && now.Minute == 0 && ev.IsReminderTriggered)
                {
                    ev.IsReminderTriggered = false;
                    updated = true;
                }
            }

            if (updated)
            {
                _repo.SaveData(data);
            }

           // RefreshUiData(data);
        }

        private void RefreshUiData(CalendarData externalData = null)
        {
            _cachedData = externalData ?? _repo.LoadData();

            // Transform the structured schedule data, ordering sequentially by day index and time
            var projection = _cachedData.Events
                .OrderBy(x => x.StartTime.DayOfWeek)
                .ThenBy(x => x.StartTime.TimeOfDay)
                .Select(x => new {
                    x.Id,
                    Day = x.StartTime.DayOfWeek.ToString(),
                    Time = x.StartTime.ToString("hh:mm tt"),
                    Activity = x.Title,
                    Notes = x.Description
                }).ToList();

            dgvEvents.DataSource = null;
            dgvEvents.DataSource = projection;

            //Hide structural identification properties from the end-user layout view
            if (dgvEvents.Columns["Id"] != null) dgvEvents.Columns["Id"].Visible = false;

            dgvEvents.Columns["Day"].Width = 110;
            dgvEvents.Columns["Time"].Width = 110;
            dgvEvents.Columns["Activity"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvEvents.Columns["Notes"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            PopulateTimetableSlots();
        }

        private void PopulateTimetableSlots()
        {
            if (_dayPanels.Count < 7) return;

            for (int i = 0; i < 7; i++)
            {
                DayOfWeek columnDay = FullWeekDays[i];
                Panel targetPanel = _dayPanels[i];
                targetPanel.Controls.Clear();

                // Set custom accent highlighting themes on the active live weekday panel column
                if (DateTime.Today.DayOfWeek == columnDay)
                {
                    targetPanel.BackColor = Color.FromArgb(32, 45, 60);
                }
                else
                {
                    targetPanel.BackColor = Color.FromArgb(26, 26, 26);
                }

                // Construct structural week layout card title labels
                Label lblDayHeader = new Label
                {
                    Text = $"{columnDay.ToString()}\n" + "—".PadRight(18, '—'),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = DateTime.Today.DayOfWeek == columnDay ? Color.FromArgb(0, 122, 255) : Color.DarkGray,
                    Location = new Point(8, 8),
                    Size = new Size(targetPanel.Width - 16, 32)
                };
                targetPanel.Controls.Add(lblDayHeader);

                // Fetch explicitly targeted item structures corresponding to the week panel iteration
                var dayClasses = _cachedData.Events
                    .Where(x => x.StartTime.DayOfWeek == columnDay)
                    .OrderBy(x => x.StartTime.TimeOfDay)
                    //.Take(5)
                    .ToList();

                int innerYOffset = 45;
                foreach (var cls in dayClasses)
                {
                    Label lblClassTag = new Label
                    {
                        Text = $"🎯 [{cls.StartTime.ToString("hh:mm tt")}]\n    {cls.Title}",
                        Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                        ForeColor = Color.FromArgb(220, 220, 220),
                        Location = new Point(8, innerYOffset),
                        Size = new Size(targetPanel.Width - 16, 36),
                        Cursor = Cursors.Hand,
                        Tag = cls.Id
                    };

                    // Mouse interactive element styling shifts
                    lblClassTag.MouseEnter += (s, e) => ((Label)s).ForeColor = Color.FromArgb(0, 122, 255);
                    lblClassTag.MouseLeave += (s, e) => ((Label)s).ForeColor = Color.FromArgb(220, 220, 220);

                    // Bind grid click gestures directly into item configuration views
                    lblClassTag.Click += (s, e) => {
                        Guid assignedId = (Guid)((Label)s).Tag;
                        ProcessEditAction(assignedId);
                    };

                    targetPanel.Controls.Add(lblClassTag);
                    innerYOffset += 40;
                }
            }
        }

        private Guid? GetSelectedEventId()
        {
            if (dgvEvents.SelectedRows.Count > 0) return (Guid)dgvEvents.SelectedRows[0].Cells["Id"].Value;
            if (dgvEvents.CurrentRow != null) return (Guid)dgvEvents.CurrentRow.Cells["Id"].Value;
            return null;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.Hide(); // Run headlessly inside the Windows task tray
            }
        }
    }
}
