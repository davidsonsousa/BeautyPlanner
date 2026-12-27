# Beauty Planner

## Build status
![Beauty Planner](https://github.com/davidsonsousa/BeautyPlanner/actions/workflows/build-test.yml/badge.svg)

## What is it?
BeautyPlanner is a multi-service booking platform for a beauty salon, built as a .NET practice project. It consists of 7 apps:

* 6 REST APIs — **Identity** (self-hosted JWT auth via ASP.NET Core Identity), **Tenant**, **Staff**, **Catalog**, **Client** and **Booking** — each with its own SQL Server database and EF Core migrations
* 1 **Blazor Web UI** (`InteractiveServer`) with role-based navigation and pages for **Admin**, **Staff** and **Client** roles

All API endpoints are protected by JWT Bearer tokens; the web app calls the APIs using the token issued by the Identity service.

## Why?
Because I need a pet project to practice a couple of things.

## What is this project using?
###### (or: _What I intend to practice with this project?_)
* [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/)
* [C#](https://www.microsoft.com/net/tutorials/csharp/getting-started)
* [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)

## Running the project

### Prerequisites
* .NET SDK 10 (repo pins `10.0.402` in `global.json` with `rollForward: latestFeature`)
* A local SQL Server (Windows integrated security) with the 6 service databases created and migrations applied:
  `dotnet ef database update --project src/<Name>Service/BeautyPlanner.<Name>Service --startup-project src/<Name>Service/BeautyPlanner.<Name>Service.Api`
* The [Aspire CLI](https://learn.microsoft.com/dotnet/aspire/get-started/aspire-cli) (v17.0.2) — `winget install --exact --id Microsoft.Aspire` — or the [DNX fallback](https://learn.microsoft.com/dotnet/core/dotnet-executable): `dnx --yes aspire.cli@17.0.2`

### Run everything at once (MS Aspire)
From the repo root:

```powershell
dotnet run --project src/BeautyPlanner.AppHost
```

The Aspire CLI starts the dashboard and all 7 apps in one go. The dashboard URL is printed in the console (typically `https://localhost:17000/login?t=...`) — open it to see the resources, their logs, and OpenTelemetry traces (traces, metrics and logs are exported to the dashboard over OTLP via the shared `BeautyPlanner.ServiceDefaults` project).

All apps keep the **same ports** as when running them individually (see `launchSettings.json` per project), so the web app's hardcoded CORS origins keep working:

| App | URL |
|---|---|
| Web app | `http://localhost:5000` / `https://localhost:7443` |
| Identity API | `https://localhost:7290` |
| Tenant API | `https://localhost:7281` |
| Staff API | `https://localhost:7234` |
| Catalog API | `https://localhost:7168` |
| Client API | `https://localhost:7063` |
| Booking API | `https://localhost:7152` |
| Aspire dashboard | `https://localhost:17000` |

Stop everything with `CTRL+C` in the Aspire CLI console.

### Run a single service
Each service can also be started on its own, e.g.:

```powershell
dotnet run --project src/IdentityService/BeautyPlanner.IdentityService.Api
```

(When running only the web app without Aspire, start the APIs it depends on first.)