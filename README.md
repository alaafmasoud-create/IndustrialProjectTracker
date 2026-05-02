# Industrial Project Tracker

A C#/.NET web application for tracking industrial automation, electrical, and factory projects.

The project is designed as a GitHub portfolio project that demonstrates clean C# structure, ASP.NET Core Razor Pages, Entity Framework Core, SQLite persistence, dashboard metrics, project status tracking, task management, milestones, risks, notes, and a small JSON API.

---

## Features

- Project dashboard with total, active, delayed, completed and open-task metrics.
- Industrial project records with code, client, site, department, manager, dates and budget.
- Project status and priority management.
- Task list per project with owner, due date, status and priority.
- Milestones and risk register.
- Project notes / logbook.
- Search and filter by project status.
- SQLite database created automatically on first run.
- Seed data included for quick demo.
- Lightweight API endpoints:
  - `GET /api/projects`
  - `GET /api/projects/{id}`
- xUnit tests for core domain logic.
- GitHub Actions CI workflow.

---

## Tech Stack

- C#
- .NET 8
- ASP.NET Core Razor Pages
- Entity Framework Core
- SQLite
- xUnit
- GitHub Actions

---

## Solution Structure

```text
IndustrialProjectTracker/
├── src/
│   ├── IndustrialProjectTracker.Core/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── Services/
│   ├── IndustrialProjectTracker.Infrastructure/
│   │   ├── Data/
│   │   └── Repositories/
│   └── IndustrialProjectTracker.Web/
│       ├── Pages/
│       └── wwwroot/
├── tests/
│   └── IndustrialProjectTracker.Tests/
├── docs/
├── .github/workflows/
├── IndustrialProjectTracker.sln
├── README.md
└── LICENSE
```

---

## Run Locally

### Requirements

Install the .NET SDK 8.0 or newer.

### Commands

```bash
git clone https://github.com/YOUR-USERNAME/IndustrialProjectTracker.git
cd IndustrialProjectTracker

dotnet restore
dotnet build
dotnet test

dotnet run --project src/IndustrialProjectTracker.Web
```

Then open the local URL shown in the terminal, usually:

```text
https://localhost:5001
```

or

```text
http://localhost:5000
```

The database file is created automatically here:

```text
src/IndustrialProjectTracker.Web/App_Data/industrial-projects.db
```

---

## Suggested GitHub Repository Description

```text
A C#/.NET industrial project tracker for automation, electrical, factory, and vision-system projects. Includes dashboard metrics, task tracking, milestones, risks, notes, SQLite database, API endpoints, and unit tests.
```

---

## Suggested LinkedIn Text

```text
I built Industrial Project Tracker, a C#/.NET application designed for industrial automation and factory project coordination.

The app includes project status tracking, task ownership, milestones, risk management, notes, dashboard metrics, SQLite persistence, API endpoints, and unit tests.

This project helped me practice clean C# structure, ASP.NET Core Razor Pages, Entity Framework Core, and practical software design for real industrial workflows.

#CSharp #DotNet #ASPNETCore #SQLite #IndustrialAutomation #SoftwareEngineering #GitHub
```

---

## Roadmap

- Add authentication and user roles.
- Add PDF project report export.
- Add Excel export.
- Add Kanban board view.
- Add supplier/material tracking.
- Add project attachments.
- Add charts for delays, budget and task completion.
- Add Docker support.

---

## License

MIT License.

----
> Built by Alan Masoud
