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

 .NET SDK 8.0 or newer.



## License

MIT License.

----
> Built by Alan Masoud
