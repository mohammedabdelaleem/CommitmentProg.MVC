# Commitments Programme Management System

An ASP.NET Core MVC application for organizing daily commitments and duty schedules. The system supports planning commitments by date, recording their time, location, attendance, and assigned branches, and producing a formatted Arabic Word document for the daily programme.

The repository is organized as a multi-project .NET solution. Its source describes a military context and includes role-based access for daily planning and administrative management.

> **Project status:** The repository includes application source and EF Core migrations. No verified public demo, deployment workflow, automated test project, or screenshots of the running app were found. Configure SQL Server and local role data before running the application.

## Features

### Daily planning

- View a date-based calendar and retrieve plan events for a selected month.
- Create, edit, view, and delete daily plans.
- Add commitments with their schedule information, place, and assigned branches.
- Record attendance for commitments.
- Generate daily plans for the current month.
- Choose whether internal or external commitments appear first.
- Hide selected commitments from reports.
- Save drafts while editing and restore lookup information for draft content.
- Export the daily plan as a formatted Arabic `.docx` document with internal/external commitment tables and signature fields.

### Duty schedules and administration

- Manage duty schedules and view schedule details.
- Administer the reference data used by planning, including branches, places, commitment types, officers, and ranks.
- Manage application users and roles through the admin area.
- Use an admin dashboard for summary information.

Daily planning actions are restricted to the `DailyPlanner` role in the relevant controller. The administrative area applies the `Admin` role. No default sign-in credentials are documented here; configure roles and users through a controlled local setup.

## Typical workflow

1. A daily planner opens the calendar and selects a date.
2. The planner creates or edits the plan and adds commitments, times, places, attendance, and branches.
3. The planner sets the desired internal/external display order and saves the plan.
4. The plan can be viewed or exported to a Word document for distribution.
5. Administrators maintain duty schedules and the reference records used by planners.

## Architecture and technology

| Project | Responsibility |
| --- | --- |
| `CommitmentsProgramme.Mvc` | ASP.NET Core MVC app, Razor views, controllers, admin area, view models, and application service registration |
| `CommitmentsProgramme.Application` | Application interfaces and service contracts |
| `CommitmentsProgramme.Domain` | Domain entities and related models |
| `CommitmentsProgramme.Infrastructure` | EF Core `AppDbContext`, SQL Server persistence, repositories, services, and migrations |
| `CommitmentsProgramme.Common` | Shared resource and common application types |
| `CommitmentsProgramme.Utilities` | Shared constants, roles, extensions, and helper code |

**Verified stack:** C#, .NET 9, ASP.NET Core MVC, Entity Framework Core 9, SQL Server, ASP.NET Core Identity, Mapster, and Open XML document generation. The UI uses Razor, HTML, CSS, Bootstrap, and JavaScript.

The web project configures Identity, session, a SQL Server `AppDbContext`, and role-based cookie authentication. EF Core migrations live in the infrastructure project. The web project also references Stripe.net, but the inspected controllers do not show a checkout/payment workflow; payments are not listed as an implemented feature.

## Repository layout

```text
CommitmentsProgramme2.sln
CommitmentsProgramme.Mvc/             MVC web application
  Areas/Admin/                         Admin controllers and views
  Controllers/                         Calendar and daily planning workflows
  Services/                            Planning, calendar, dashboard, and duty schedule services
  ViewModels/                          MVC view models
  Views/                               Razor pages and partial views
  wwwroot/                             Static UI assets
CommitmentsProgramme.Application/     Application interfaces
CommitmentsProgramme.Common/          Shared resources and common types
CommitmentsProgramme.Domain/          Domain models
CommitmentsProgramme.Infrastructure/  EF Core persistence, repositories, migrations
CommitmentsProgramme.Utilities/       Shared constants and extensions
```

## Prerequisites

- .NET 9 SDK
- SQL Server (local SQL Server, LocalDB, or another SQL Server instance)
- EF Core CLI (`dotnet-ef`) to apply migrations

Install the matching EF Core CLI if needed:

```bash
dotnet tool install --global dotnet-ef --version 9.0.9
```

## Configuration

The application reads the SQL Server connection string at `ConnectionStrings:constr`. The checked-in `appsettings.json` uses a local SQL Server connection string; replace it for your environment. For local development, keep machine-specific values in User Secrets instead of committing them:

```bash
dotnet user-secrets set "ConnectionStrings:constr" "Server=.;Database=CommitmentsProgramme;Trusted_Connection=True;TrustServerCertificate=True;" --project CommitmentsProgramme.Mvc/CommitmentsProgramme.Mvc.csproj
```

For a remote database, use an appropriate protected connection string and TLS settings. Environment variables can supply the same setting with a double underscore: `ConnectionStrings__constr`.

## Database and migrations

EF Core migrations are included in `CommitmentsProgramme.Infrastructure`. From the solution root, apply them to the configured database:

```bash
dotnet ef database update --project CommitmentsProgramme.Infrastructure/CommitmentsProgramme.Infrastructure.csproj --startup-project CommitmentsProgramme.Mvc/CommitmentsProgramme.Mvc.csproj
```

To add a migration after a model change:

```bash
dotnet ef migrations add <MigrationName> --project CommitmentsProgramme.Infrastructure/CommitmentsProgramme.Infrastructure.csproj --startup-project CommitmentsProgramme.Mvc/CommitmentsProgramme.Mvc.csproj
```

Review the migration and seed configuration before applying it to a shared database.

## Run locally

From the repository root:

```bash
dotnet restore CommitmentsProgramme2.sln
dotnet run --project CommitmentsProgramme.Mvc/CommitmentsProgramme.Mvc.csproj
```

The checked-in Development launch settings define:

- `http://localhost:2020`
- `https://localhost:2010`

Open the URL printed by `dotnet run`. You will need an account with the appropriate application role to access planning and administration features.

## Screenshots

The repository may include UI assets, but no verified screenshots of the running application were identified. Add screenshots captured from a local run here:

```text
<!-- Replace these placeholders with genuine screenshots before publishing. -->
![Daily programme calendar](docs/images/daily-calendar.png)
![Daily plan and commitments](docs/images/daily-plan.png)
![Arabic Word export](docs/images/daily-plan-export.png)
![Admin duty schedule](docs/images/admin-duty-schedule.png)
```

## API and documentation

This is an MVC application with controller actions and JSON/partial-view responses for interactive calendar and planning screens. No Swagger/OpenAPI configuration or standalone public API reference was found in the project files.

## Testing

No automated test project or test instructions were found in the repository. Build the solution locally with:

```bash
dotnet build CommitmentsProgramme2.sln
```

## Deployment and demo

No deployment manifests, CI/CD workflow, or verified live demo URL were found. Add a demo link only after confirming the application is deployed and its database and role configuration are ready.

## Security and operational data

- Keep connection strings and any real user or operational information out of public source files, seed data, screenshots, and demo environments.
- Use role-protected accounts and configure least-privilege access before exposing the application beyond a local development environment.
- Uploaded or generated files and database backups may contain operational details; store them only in an approved, access-controlled location.
- The checked-in project does not document a production deployment or security review. This README does not claim production readiness.

## Author

**Mohammed Abdelaleem** — [GitHub profile](https://github.com/mohammedabdelaleem)

Add a verified LinkedIn profile link here if you want recruiters to contact you there.
