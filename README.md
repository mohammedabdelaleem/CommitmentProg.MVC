# CommitmentProg – Scheduling and Daily Planning System

An internal-style web application for organizing daily plans, commitments and duty schedules, built with **ASP.NET Core 9 MVC**, **Entity Framework Core** and **SQL Server**.

![.NET](https://img.shields.io/badge/.NET-9-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927)

## Features

- Create, view and print daily plans and their commitments
- Calendar views and duty scheduling
- Dashboard with statistics, alerts, upcoming items and search
- Administration of reference data, users and roles
- Role-based access for administrators and planners
- Account sign-in and profile management

## Tech stack

| Area | Technology |
|---|---|
| Backend | C#, .NET 9, ASP.NET Core MVC |
| Data | Entity Framework Core 9, SQL Server, migrations |
| Security | ASP.NET Core Identity, role-based authorization |
| Mapping | Mapster |
| Frontend | Razor views, view components, HTML, CSS, JavaScript |

## Architecture

```text
CommitmentsProgramme.Mvc/             Controllers, views, services, Admin area
CommitmentsProgramme.Application/     Repository interfaces and DTOs
CommitmentsProgramme.Domain/          Entities
CommitmentsProgramme.Infrastructure/  DbContext, configurations, repositories, migrations
CommitmentsProgramme.Common/          Shared enums and resources
CommitmentsProgramme.Utilities/       Constants and extensions
```

**Patterns used:** layered architecture, Repository, Unit of Work, service layer and dependency injection.

## Getting started

**You need:** .NET 9 SDK and SQL Server.

```bash
git clone https://github.com/mohammedabdelaleem/CommitmentProg.MVC.git
cd CommitmentProg.MVC

dotnet user-secrets set "ConnectionStrings:constr" "Server=.;Database=CommitmentProg;Trusted_Connection=True;TrustServerCertificate=True;" --project CommitmentsProgramme.Mvc

dotnet tool install --global dotnet-ef
dotnet ef database update --project CommitmentsProgramme.Infrastructure --startup-project CommitmentsProgramme.Mvc
dotnet run --project CommitmentsProgramme.Mvc --launch-profile https
```

Open `https://localhost:2010`.

## Roadmap

- Stronger authorization and input validation
- Server-side draft storage
- Automated tests

## Author

**Mohammed Abdelaleem** · [GitHub](https://github.com/mohammedabdelaleem) · [LinkedIn](https://www.linkedin.com/in/mohammed-abd-el-aleem-b100992a3/) · mohammedabdelaleem20@gmail.com
