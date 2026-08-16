# Smart.Timetable

A simple Windows desktop app for parents and students to plan weekly study routines, class activities, and exam retry tracking.

This project is built with **.NET 10** and **Windows Forms**.

## Why this app?

Smart.Timetable helps families create clear, structured weekly timetables for kids. It is designed to make learning routines easier to manage and to support exam preparation with progress tracking.

## Features

- Weekly timetable view (Monday to Sunday)
- Add, edit, and remove activities
- Event reminder notifications before activity start time
- Exam retry tracker for recording attempts
- Exam records viewer with filters
- Progress chart for exam results

## Tech Stack

- .NET 10 (`net10.0-windows10.0.17763.0`)
- Windows Forms
- ScottPlot (charts)
- Microsoft.Toolkit.Uwp.Notifications (Windows toast notifications)

## Getting Started

### Prerequisites

- Windows 10/11
- .NET 10 SDK
- Visual Studio 2026 (or compatible version with WinForms support)

### Run locally

1. Clone the repository.
2. Open `Smart.Timetable.slnx` in Visual Studio.
3. Restore NuGet packages.
4. Build and run.

## Data Files

The app stores data in JSON files in the app output folder:

- `timetable.json` - timetable activities
- `exam-records.json` - exam retry and score data

## Who can use this?

- Parents building study plans for children
- Students organizing classes, homework, and revision
- Tutors helping learners maintain routine

## Notes

- This is a local desktop app and does not require a server.
- You can customize labels, layout, and activity categories to match your own needs.

## Contributing

Contributions are welcome. Feel free to fork, improve, and submit a pull request.

## License

You can add your preferred license before publishing publicly (for example, MIT License).
