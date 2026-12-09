# Campus Clinic Appointment Booking

Classroom MVP for the 420-U54-LA final project. The MVC site calls the WebAPI for doctor and appointment operations; the API uses EF Core with SQL Server. This is an overnight implementation, so read the limitations below before presenting it as complete.

## Run locally

Requirements: .NET 9 SDK and Docker Desktop.

1. Copy `.env.example` to `.env` and replace all three values with strong local-only values.
2. From this directory, run `docker compose up --build`.
3. Open <http://localhost:5000>. API health is at <http://localhost:5001/health>.
4. Use `member@campus.edu` or `admin@campus.edu` with the password you set in `IDENTITY_DEMO_PASSWORD`.

The API seeds 20 provider records on first start. Appointments are fixed 30-minute slots on the hour or half-hour. Cancellation requires more than 24 hours' notice. `docker compose down -v` removes the local database volume.

## API surface

| Method | Path | Access | Purpose |
|---|---|---|---|
| POST | `/api/auth/token` | Public | Exchange demo credentials for JWT |
| GET | `/api/resources?search=` | Public | Search providers |
| GET | `/api/resources/{id}` | Public | Provider details |
| GET | `/api/resources/{id}/availability?date=` | Public | Free half-hour slots |
| POST | `/api/bookings` | Member JWT | Request 30-minute slot |
| GET | `/api/bookings/mine` | Member JWT | List caller appointments |
| DELETE | `/api/bookings/{id}` | Owner JWT | Cancel with 24-hour rule |
| GET | `/api/admin/bookings` | Admin JWT | List all appointments |
| GET | `/api/admin/calendar?from=&to=` | Admin JWT | Appointment list for date range |
| POST | `/api/admin/bookings/{id}/approve` | Admin JWT | Approve pending appointment |
| POST | `/api/admin/bookings/{id}/reject` | Admin JWT | Reject pending appointment |
| POST/PUT/DELETE | `/api/admin/resources[/id]` | Admin JWT | Provider CRUD API |

## Architecture

```mermaid
flowchart LR
  Browser --> MVC[ASP.NET Core MVC]
  MVC -- credentials --> Auth[API token endpoint]
  Auth -- signed JWT --> MVC
  MVC -- Bearer JWT: catalog and appointment calls --> API[ASP.NET Core WebAPI]
  API --> Service[Booking service]
  Service --> DB[(SQL Server / EF Core)]
```

The SQL unique filtered index on `(DoctorId, StartsAt)` is the final atomic guard for competing requests on the same fixed slot. The service also checks for an existing overlapping booking before insert. The database rejects a duplicate even if two callers pass the service check at the same time.

## Known gaps against the specification

- Persistent Member/Admin users and roles are stored through ASP.NET Identity in the API database; MVC uses an authenticated cookie that carries the API JWT. The sign-in UI is a thin custom bridge, not the full MVC Identity UI workflow.
- ASP.NET Identity is owned by the API project rather than configured as MVC's own Identity UI stack; describe this accurately as a partial match to the rubric.
- One EF Core Code First migration is included. Compose runs migrations on API startup.
- The admin calendar is a date-ordered list, not a month/week grid.
- Both app images reached Azure Container Registry. App Service provisioning was blocked by subscription quota. See the implementation report draft for the remaining Azure SQL and Application Insights steps.
- Branch protection and team contributions are managed in the shared GitHub repository.
- Create a local `.env` from the example in each fresh checkout. It is ignored by Git. Supply SQL, JWT, and demo-password settings through environment configuration or a secret store.
- Confirm how the instructor expects “several users” to be seeded; this demo offers two shared login accounts only.
- Local build and 21 unit tests pass. The local SQL-backed concurrency check returned one `201` and one `409` for two simultaneous requests to the same fixed slot. Record a fresh demo run if presenting this result.

## AI disclosure

ChatGPT assisted with scaffolding, code drafts, documentation, and test case ideas. The team must inspect, understand, run, and adapt all generated material, and describe the actual assistance used in its submitted proposal and implementation report.
