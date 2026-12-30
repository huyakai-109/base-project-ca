# BaseProjectCA

A starter repository for a full-stack product built on **Clean Architecture + CQRS**: an ASP.NET Core 10 API
(`BE/`) and a React 19 single-page app (`FE/`). It keeps only what any project needs: authentication and
permissions, account administration, paging and search, caching, background jobs, file storage, email, realtime
notifications, observability and CI. One `Example` feature shows every pattern end to end; copy it for the first
real feature, then delete it.

The sibling `base-project` has the same features in a classic layered layout (Api → BusinessLogic → Repositories →
DataAccess → Common). Pick this one when you want use cases as commands and queries (MediatR) and separate read and
write databases.

## What is inside

| Area | Included |
|---|---|
| API | Versioned REST (`/api/v1/...`), one response envelope (`ExecutionRes` / `ResultRes<T>` / `PaginationResultRes<T>`), error codes per action, model validation returned in the same envelope, Swagger with a Bearer button |
| CQRS | MediatR commands (`ICommand`) and queries (`IQuery`), `IConsistentQuery` + `ReadAfterWriteBehaviour`: right after a user writes, their reads go to the write database, so replica lag never shows stale data |
| Data | MySQL 8.4 with EF Core 9 (Pomelo), separate `ReadDbContext` (no tracking) and `WriteDbContext`, read and write units of work that stamp `CreatedBy/At` and `UpdatedBy/At`, soft delete, optimistic concurrency, an initial migration |
| Auth | ASP.NET Identity + JWT (HMAC-SHA512): login per device, refresh, logout, change / forgot / reset password with email, lockout, new-device email |
| Permissions | Permissions are data: role claims seeded by migration, carried in the token, one authorization policy per permission; role levels so a user cannot grant a role above their own |
| Accounts | users: list, get, create, update (roles), deactivate / activate, unlock, reset password; own profile |
| Infrastructure | Redis cache, Quartz.NET clustered scheduler (own database), MinIO (private bucket, files streamed through the API), SMTP email (MailKit) with HTML templates, Excel export (ClosedXML), typed HTTP client, SignalR hub with per-user groups and a Redis backplane |
| Observability | Serilog (console, file, Loki) with access-token redaction, OpenTelemetry traces and metrics, Prometheus `/metrics`, `/healthz` |
| Frontend | Vite, TypeScript strict, React Router, TanStack Query, Tailwind CSS v4 over design tokens (light/dark), one API client (in-memory access token, single-flight refresh), auth session store, permission guards, SignalR connection factory, oxlint with layer rules |
| Dev and CI | Docker Compose for every dependency (with Mailpit, Grafana, Prometheus), GitHub Actions: format + build for the API, lint + typecheck + build for the app |

Not included on purpose: a test project, business features, screens (the app is an empty shell), a deployment
target.

## Structure

```text
global.json            .NET SDK 10
BE/
  BaseProjectCA.sln
  Domain/              entities, constants, error codes (Messages), helpers: depends on nothing else
  Application/         use cases: Features/<Feature>/{Commands,Queries}, interfaces (ports), DTOs, MediatR behaviours
  Infrastructure/      EF Core (DbContexts, configurations, migrations, repositories, units of work), Identity/JWT,
                       Redis, MinIO, email, Excel export, Quartz (own database + migrations), SignalR hub
  WebApi/              controllers, request/response models, AutoMapper profiles, filters, configuration, email templates
  Docker/              docker-compose for development, Prometheus and Grafana provisioning
FE/
  src/api/        the API client, envelope types, auth calls, SignalR connection
  src/app/        providers, router, layout, route guards, pages that compose features
  src/features/   one folder per feature (empty)
  src/shared/     components, hooks, lib, utils used by several features
```

References go one way: `WebApi → Infrastructure → Application → Domain`. Application defines the interfaces
(`IWriteUnitOfWork`, `ICacheManager`, `IStorageService`, `IExcelExportService`, `IBroadcastMessageService`, ...);
Infrastructure implements them. In the app: `shared → features → app` (enforced by oxlint).

## Run it locally

Requirements: .NET SDK 10, Node.js 22.22+ (24 LTS recommended), Docker.

```bash
# 1. Dependencies: MySQL, Redis, MinIO (+ buckets), Mailpit
docker compose -f BE/Docker/docker-compose.yml up -d baseprojectca.mysql baseprojectca.redis baseprojectca.minio baseprojectca.minio-init baseprojectca.mailpit

# 2. API on http://localhost:5198 (Swagger at /swagger). AutoMigration applies both databases' migrations
#    and the first administrator is created from Seed:Admin (Development: admin / Admin@123456).
dotnet run --project BE/WebApi

# 3. App on http://localhost:5173
npm --prefix FE install
npm --prefix FE run dev
```

`BE/WebApi/WebApi.http` has ready requests (login, profile, examples). Mail sent in development appears at
http://localhost:8025. The whole stack, API included: `docker compose -f BE/Docker/docker-compose.yml up -d --build`.

## Configuration and secrets

`appsettings.json` holds no secret: every key is present with an empty or safe value. `appsettings.Development.json`
holds development-only values that match docker-compose. Anywhere else, set secrets through user secrets or
environment variables (`Security__Jwt__Secret`, `ConnectionStrings__WriteDatabase`, ...).

The API refuses to start when a required setting is missing or unsafe (JWT secrets shorter than 64 characters or equal
to each other, a missing connection string, an unknown time zone, no CORS origin).

| Setting | Purpose |
|---|---|
| `ConnectionStrings:WriteDatabase` / `ReadDatabase` / `QuartzDatabase` | primary, read replica (may be the same server), Quartz job store |
| `Replication:ReadDelay` | milliseconds after a write during which that user's consistent queries read the primary |
| `Security:Jwt:*` | token secrets, lifetimes, issuer, audience |
| `Security:Lockout:*` | failed-login lockout |
| `Security:Email:*` | subjects and template paths of the account emails, reset-password page URL |
| `Seed:Admin:UserName` / `Password` / `Email` | first administrator (SuperAdmin), created at startup if it does not exist |
| `Cors:AllowedOrigins` | the app's origins (never `*`) |
| `App:TimeZone` | zone for local dates and job schedules |
| `Redis:*` | cache and SignalR backplane |
| `MinIO:*` | endpoint, keys, bucket |
| `Smtp:*` | host, port, credentials, sender |
| `Quartz:Jobs:ExampleJob:Cron` | schedule of the sample job (empty = not scheduled) |
| `AutoMigration`, `EnableSwagger` | off by default; on in Development |
| `LuckyPennyLicense` | AutoMapper and MediatR licence key |

## Adding a feature

Backend, following `Example`:

1. `Domain`: entity in `Entities/` (inherit `BaseEntity`, add `IIsDeletedEntity` for soft delete), column limits in
   `Constants/FieldLimits.cs`, error codes in `Messages/<Feature>ControllerMsg.cs`, permissions in
   `PermissionConstants.cs` and `RolePolicyConstants.cs`.
2. `Infrastructure`: configuration in `DataAccess/Configurations/` (query filter), one line in
   `BaseDbContext.OnModelCreating`, then a migration:
   `dotnet ef migrations add <Name> --project BE/Infrastructure --startup-project BE/WebApi --context WriteDbContext --output-dir DataAccess/Migrations`.
3. `Application`: `Features/<Feature>/Commands/*Command.cs` and `Queries/*Query.cs`, each a record plus its handler.
   Commands use `IWriteUnitOfWork`, queries `IReadUnitOfWork`; a query that must see the caller's own write is an
   `IConsistentQuery`. Return an error code for business failures; validate before mutating.
4. `WebApi`: request/response models, an AutoMapper profile and a controller (inherit `BaseController`, send through
   `ISender`, one policy per action, `try/catch → Logger.LogError(ex, ...) → InternalServerError`).

Frontend: API calls in `src/api/<feature>.ts` (through `request`), hooks and components in `src/features/<feature>/`,
the page added to `src/app/router.tsx`.

## Conventions worth knowing

- A business failure is HTTP 400 (409 for a concurrency conflict) with `errorCode` (`<Feature>.<Action>.<Reason>`);
  the client branches on the code, `error` is for humans.
- Never set audit fields in a handler: `WriteUnitOfWork.SaveChanges()` stamps them (`Guid.Empty` in jobs), trims
  strings, turns blanks into `null` and turns `Delete` on a soft-deletable entity into `IsDeleted = true`.
- A sort column from a request is checked against an allow-list (or `QueryHelper.HasProperty`) before it reaches a
  query.
- Times are stored in UTC; local dates and job schedules use `App:TimeZone`.
- The access token lives in memory in the browser; this API returns the refresh token in the body, and the app keeps it
  in `sessionStorage` for the tab.
- Jobs open their own DI scope inside `Execute`; register each job as transient and schedule it from a hosted service.
- Two databases, two migration histories (`WriteDbContext`, `QuartzContext`): always pass `--context`.

## Versions

| | |
|---|---|
| Backend | .NET 10, ASP.NET Core 10.0.16, EF Core 9.0.21 + Pomelo 9.0.0 (Pomelo has no EF Core 10 release yet), MediatR 14.1.0, Asp.Versioning 10.2.1, AutoMapper 16.2.0, Swashbuckle 10.3.1, Serilog.AspNetCore 10.0.0, OpenTelemetry 1.20, Quartz 3.22.7, Minio 7.0.0, MailKit 5.2.0, ClosedXML 0.105.1 |
| Frontend | React 19.3, React Router 8.5, TanStack Query 5.108, Vite 8.4, TypeScript 7.1, Tailwind CSS 4.3, oxlint 1.99, @microsoft/signalr 10.0 |
| Services | MySQL 8.4, Redis 7.4, MinIO, Mailpit, Loki, Prometheus, Grafana (pinned tags in docker-compose) |

## Built from

`clean-arch-main` (BaseCleanNet8): its layers, CQRS, read/write split, auth and account features are kept. Upgraded
to .NET 10 and the package versions of `base-project`, and completed with what `base-project` has: CORS allow-list,
startup validation, admin seed from configuration, observability, SignalR hub, Example feature, file validation,
Excel export, Docker Compose, CI and the frontend shell.
