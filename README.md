# Oclock

A minimalist desktop application for tracking multiple world clocks simultaneously. Perfect for anyone who needs to keep track of different time zones at a glance.

## Features

- **Multiple Time Zones**: Display up to 12 different time zones at once
- **Minimalist Design**: Clean, unobtrusive interface that stays out of your way
- **Color-Coded Dates**: 
  - 🟢 Green text for times in the future (tomorrow)
  - 🔴 Red text for times in the past (yesterday)
  - ⚪ Gray text for the current day
- **Expandable/Collapsible View**: Toggle between compact and expanded views to show more or fewer countries
- **Draggable Interface**: Move the window anywhere on your screen for optimal positioning
- **Auto-Updating**: Clocks update every second to show accurate current times
- **Country Flags**: Visual indicators for each time zone

## Supported Countries

The application currently displays times for:
- Argentina
- Australia
- Brazil
- Canada
- Chile
- Colombia
- Costa Rica
- Dominican Republic
- Germany
- Mexico
- Nicaragua
- United States (Eastern)

## Requirements

- Windows OS
- .NET 8.0 Runtime (if running pre-built executable)
- .NET 8.0 SDK (if building from source)

## Building from Source

1. Clone the repository:
```bash
git clone https://github.com/MatiasGabrielTommasi/Oclock.git
cd Oclock
```

2. Open the solution in Visual Studio or build via command line:
```bash
dotnet build Oclock/Oclock.csproj
```

3. Run the application:
```bash
dotnet run --project Oclock/Oclock.csproj
```

## Usage

- **Move the window**: Click and drag anywhere on the window to reposition it
- **Toggle countries**: Click the flags button to expand/collapse the view and show more or fewer countries
- The application automatically centers at the bottom of your primary screen on startup

## Technology Stack

- **Framework**: .NET 8.0
- **UI**: Windows Forms
- **Language**: C#

## License

This project is open source and available for personal and commercial use.

## Contributing

Contributions, issues, and feature requests are welcome! Feel free to check the issues page.

---

Made with ❤️ for time zone travelers and remote workers

