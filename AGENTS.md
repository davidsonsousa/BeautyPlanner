# AGENTS.md — BeautyPlanner

Rules for AI agents and contributors. Read `PLAN.md` first for the phased roadmap.

## Ground rules
- **Read `PLAN.md` before doing anything.** It is the source of truth for scope, phase status, and acceptance criteria.
- **Make targeted edits.** Change only what the task requires; follow surrounding style. Do not reformat, rename, or refactor unrelated code.
- **Never edit `bin/`, `obj/`, `migrations` auto-generated output, or lockfiles** by hand. Regenerate migrations with `dotnet ef`.
- **Verify before checking off a task in `PLAN.md`:** run `dotnet build` (and `dotnet test` for new/changed behavior) and confirm success. Only mark `[x]` when green.
- Keep new C# files **CRLF** line endings (`end_of_line = crlf` is enforced; run `dotnet format <slnx>` once to auto-fix).

## Stack
- **Target framework:** `net10.0` (every project).
- **SDK:** `10.0.402` pinned in `global.json` (`rollForward: latestFeature`).
- **Test runner:** `Microsoft.Testing.Platform` (xunit.v3) — run with `dotnet test`, not `vstest`.
- **No central package management** — each `.csproj` declares explicit `Version=`.

## Key packages / libraries
- **EF Core:** `Microsoft.EntityFrameworkCore` + `.SqlServer` + `.Design`/`.Tools` — `10.0.13` (most services) / `10.0.16` (Identity). In tests: `Microsoft.EntityFrameworkCore.InMemory`.
- **Auth:** `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.13 (Shared); `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.16 (Identity only).
- **API:** `Asp.Versioning.Mvc` 10.2.1, `Microsoft.AspNetCore.OpenApi`.
- **Serialization:** `Newtonsoft.Json` 13.0.4.
- **Shared framework:** most projects also have `<FrameworkReference Include="Microsoft.AspNetCore.App" />`.
- **Tests:** `xunit.v3.mtp-v2` 4.0.2, `Moq` 4.21.0, `Microsoft.Testing.Extensions.CodeCoverage` 18.12.0.

## Layout
- Root `BeautyPlanner.slnx` references all projects below.
- `src/BeautyPlanner.Shared/` — cross-cutting: `Result`/`Result<T>`, auth (`Infrastructure/Auth`), `Constants` (Roles/Policies), `Interfaces`, domain base types.
- `src/<Name>Service/BeautyPlanner.<Name>Service/` — **Core** (class lib): `Application/{Models,Services}` + `Services/Interfaces`, `Domain/Entities`, `Infrastructure/Persistence`, `Migrations`.
- `src/<Name>Service/BeautyPlanner.<Name>Service.Api/` — **Web API** (hosts controllers, `Program.cs`, `appsettings.json`, `launchSettings.json`).
- `tests/BeautyPlanner.<Name>Service.UnitTests/` — xunit.v3 tests (Identity also tests services + managers).
- Services: `Tenant`, `Client`, `Booking`, `Catalog`, `Staff`, `Identity`.
- Each service folder has its own `<Name>Service.slnx`; CI lives in `.github/workflows/<name>-ci.yml`.

## Conventions
- Nullable + implicit usings enabled; `4`-space indent; **CRLF**; PascalCase types/members; interfaces prefixed `I`.
- Services expose plain **interfaces** (`IXxxService` / `IXxxStore`) so they are Moq-able; concrete `UserManager`/`RoleManager` are NOT mocked (use DI over in-memory EF in tests).
- Cross-service identity key is `vanityId` (Guid). Roles: `Admin`/`Staff`/`Client`; policies in `Shared/Constants/Policies.cs`.

## Build / test / format commands
Per service (substitute `X`), from repo root:
```
dotnet build src/XService/BeautyPlanner.XService.slnx
dotnet test  tests/BeautyPlanner.XService.UnitTests
dotnet format src/XService/BeautyPlanner.XService.slnx --verify-no-changes
```
Shared and whole-repo:
```
dotnet build src/BeautyPlanner.Shared/BeautyPlanner.Shared.slnx
dotnet test  tests/BeautyPlanner.Shared.Tests
dotnet build BeautyPlanner.slnx        # everything
dotnet format BeautyPlanner.slnx --verify-no-changes
```
EF migrations (Identity example):
```
dotnet ef migrations add <Name> --project src/IdentityService/BeautyPlanner.IdentityService --startup-project src/IdentityService/BeautyPlanner.IdentityService.Api
```
