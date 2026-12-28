# Chapel Hill .NET User Group Website

A modern Blazor WebAssembly application for the Chapel Hill .NET User Group community.

**Status:** This site is no longer hosted. The repository is retained for reference.

## Project Overview

This is a static website built with Blazor WebAssembly and styled with Tailwind CSS. The site showcases:

- **Events**: Upcoming and past .NET community events
- **Organizers**: Community leaders and their information
- **About**: Information about the user group
- **Modern UI**: Dark/light mode toggle and responsive design

## Technology Stack

- **.NET 9.0**: Unsupported; an upgrade to a supported .NET version is pending
- **Blazor WebAssembly**: Client-side web application framework
- **Tailwind CSS**: Utility-first CSS framework
- **Blazicons**: Icon libraries (FontAwesome, Lucide, Devicon)

## Project Structure

```
chapelhilldotnet.web/
├── Components/          # Reusable Blazor components
│   ├── EventCard.razor     # Event display component
│   └── OrganizerCard.razor # Organizer profile component
├── Data/               # Static data classes
│   ├── EventsList.cs      # Event data
│   └── OrganizersList.cs  # Organizer data
├── Layout/             # Layout and navigation components
│   ├── MainLayout.razor   # Main page layout
│   ├── NavMenu.razor      # Navigation menu
│   ├── Footer.razor       # Site footer
│   └── DarkModeToggle.razor # Theme switcher
├── Models/             # Data models
│   ├── Event.cs          # Event model
│   ├── Organizer.cs      # Organizer model
│   └── Feature.cs        # Feature model
├── Pages/              # Page components
│   ├── Home.razor        # Homepage
│   ├── Events.razor      # Events listing
│   ├── About.razor       # About page
│   └── Error.razor       # Error page
└── wwwroot/            # Static assets
    ├── css/              # Stylesheets
    ├── images/           # Images and assets
    └── index.html        # Entry point

chapelhilldotnet.Tests/
├── Components/         # Unit tests for components
│   ├── EventCardTests.cs
│   └── OrganizerCardTests.cs
└── Layout/             # Unit tests for layout components
    └── DarkModeToggleTests.cs

chapelhilldotnet.E2ETests/
├── NavigationTests.cs  # E2E tests for navigation
├── DarkModeTests.cs    # E2E tests for dark mode
└── EventsPageTests.cs  # E2E tests for Events page
```

## Development Guidelines

### Coding Standards
- Follow Microsoft C# coding conventions
- Use PascalCase for public members
- Use camelCase for private fields and local variables
- Prefer explicit types over `var` for clarity
- Use meaningful component and method names

### Blazor Component Patterns
- Keep components focused and single-purpose
- Use `@code` blocks for component logic
- Implement proper parameter binding with `[Parameter]`
- Use CSS isolation for component-specific styles
- Follow the Container/Presenter pattern where applicable

### Styling Conventions
- Use Tailwind utility classes for styling
- Implement responsive design with Tailwind breakpoints
- Support both dark and light themes
- Maintain consistent spacing and typography

### Data Management
- Store static data in dedicated classes in the `Data` folder
- Use strongly-typed models in the `Models` folder
- Implement proper data validation where needed

## Key Features

### Dark Mode Support
The application includes a comprehensive dark mode toggle that:
- Switches between light and dark themes
- Persists user preference in localStorage
- Uses Tailwind's dark mode utilities

### Responsive Design
- Mobile-first approach
- Tailwind responsive utilities
- Optimized for various screen sizes

### Performance Optimizations
- Blazor WebAssembly for client-side execution
- Minimal bundle size
- Optimized images and assets

## Development Commands

```bash
# Build the project
dotnet build

# Run in development mode
dotnet run --project chapelhilldotnet.web/chapelhilldotnet.web.csproj

# Run all tests (see E2E prerequisites below)
dotnet test

# Run unit tests only
dotnet test chapelhilldotnet.Tests/chapelhilldotnet.Tests.csproj

# Run E2E tests (see prerequisites below)
dotnet test chapelhilldotnet.E2ETests/chapelhilldotnet.E2ETests.csproj

# Build the site for distribution
dotnet publish chapelhilldotnet.web/chapelhilldotnet.web.csproj -c Release
```

## Testing

This project includes comprehensive test coverage using industry-standard tools:

### Unit Tests (bUnit)

The project uses **bUnit** for testing Blazor components. Unit tests are located in the `chapelhilldotnet.Tests` project.

**Running Unit Tests:**
```bash
dotnet test chapelhilldotnet.Tests/chapelhilldotnet.Tests.csproj
```

**Test Coverage:**
- **EventCard Component**: Tests for rendering event information, dates, and locations
- **OrganizerCard Component**: Tests for displaying organizer profiles and social links
- **DarkModeToggle Component**: Tests for theme switching functionality

### End-to-End Tests (Playwright)

The project uses **Playwright** for end-to-end testing. E2E tests are located in the `chapelhilldotnet.E2ETests` project.

**Prerequisites:**
```bash
# Install Playwright browsers (first time only)
cd chapelhilldotnet.E2ETests
dotnet build
pwsh bin/Debug/net9.0/playwright.ps1 install
```

**Running E2E Tests:** From the repository root, start the HTTPS profile in one terminal:
```bash
dotnet run --project chapelhilldotnet.web/chapelhilldotnet.web.csproj --launch-profile https
```

Then run the tests in another terminal:
```bash
dotnet test chapelhilldotnet.E2ETests/chapelhilldotnet.E2ETests.csproj
```

The tests use `https://localhost:7105`; a trusted .NET development HTTPS certificate may be required.

**Test Coverage:**
- **Navigation Tests**: Page routing, links, and navigation flows
- **Dark Mode Tests**: Theme toggle, persistence, and styling
- **Events Page Tests**: Event display, responsiveness, and interactions

### Testing Best Practices

When writing tests:
1. Follow the Arrange-Act-Assert pattern
2. Use descriptive test names that explain what is being tested
3. Test one thing per test method
4. Mock external dependencies appropriately
5. Ensure tests are independent and can run in any order
6. Update tests when modifying components

For more details on E2E testing, see `chapelhilldotnet.E2ETests/README.md`.

## Contributing

When contributing to this project:

1. Follow the established coding conventions
2. Ensure responsive design principles
3. Test both light and dark themes
4. Maintain component isolation
5. Update documentation as needed
6. **Write tests for new features and components**
7. **Ensure all tests pass before submitting a pull request**

## File Naming Conventions

- **Components**: PascalCase with `.razor` extension
- **Models**: PascalCase with `.cs` extension
- **Pages**: PascalCase with `.razor` extension
- **CSS Files**: kebab-case with `.css` extension
- **Images**: lowercase with underscores

This structure and these conventions help maintain code quality and make the project more maintainable for the community.

## License

The project is available under the [MIT License](LICENSE).
