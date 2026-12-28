# End-to-End Tests

This directory contains E2E tests using Playwright for .NET.

## Prerequisites

Before running the tests, you need to:

1. Install Playwright browsers (required on first run only):

```bash
cd chapelhilldotnet.E2ETests
dotnet build
pwsh bin/Debug/net11.0/playwright.ps1 install
```

## Running the Tests

From the repository root, start the application with the HTTPS profile in one terminal:
```bash
dotnet run --project chapelhilldotnet.web/chapelhilldotnet.web.csproj --launch-profile https
```

Run the tests from the repository root in another terminal:
```bash
dotnet test chapelhilldotnet.E2ETests/chapelhilldotnet.E2ETests.csproj
```

## Test Structure

- **NavigationTests.cs** - Tests for page navigation and routing
- **DarkModeTests.cs** - Tests for dark mode toggle functionality
- **EventsPageTests.cs** - Tests for the Events page interactions

## Configuration

The tests use `https://localhost:7105`, configured in `BlazorPageTest.cs`. The setup fixture attempts to start the application if it is not already reachable. Trust the .NET development HTTPS certificate if necessary.

## Debugging Tests

To debug Playwright tests with headed browser:
```bash
HEADED=1 dotnet test
```

## Troubleshooting

If tests fail with browser errors:
1. Ensure Playwright browsers are installed: `pwsh bin/Debug/net11.0/playwright.ps1 install`
2. Check that the application is running on the correct port
3. Verify no firewall is blocking localhost connections
