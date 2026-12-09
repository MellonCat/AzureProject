# Campus Clinic Appointment Booking — Implementation Report Draft

**Course:** 420-U54-LA — Cloud Computing and Cybersecurity
**Team:** Kyle Galbraith, Luis Rodriguez, Dennis Kanatselis
**Domain:** Health/clinic appointments
**Submission date:** December 9, 2026

> Draft generated from the current workspace implementation. The team must verify it against the final code and replace every bracketed item with real evidence. Do not report Azure deployment, Identity, migrations, or test results as completed unless the team completes and verifies them.

## Abstract

Campus Clinic is a prototype appointment booking application for a student health service. It separates an ASP.NET Core MVC presentation layer from an ASP.NET Core WebAPI and stores doctors and appointments in SQL Server through Entity Framework Core. Members can search providers, request appointments, review their bookings, and cancel subject to a 24-hour notice rule. Administrators can review pending requests and view appointments over a date range. A JWT protects API operations, and a SQL unique filtered index supports race-safe reservation of fixed half-hour slots. The current implementation is a local classroom MVP. It does not yet meet all production, identity, deployment, or reporting requirements in the project specification.

## 1. Introduction and scope

The application addresses the scheduling workflow between campus clinic patients and providers. The prototype limits bookings to half-hour slots starting on the hour or half-hour. A booking request begins in Pending status. An administrator can approve or reject it. Members can view their appointment list and cancel their own eligible bookings more than 24 hours before the start time.

The domain contains providers rather than real medical records. No health notes, diagnoses, payments, or sensitive clinical details are stored. Seed data adds twenty fictional providers with specialties and clinic rooms. Two shared classroom accounts are currently used for the member and admin demo roles.

## 2. Requirements and implementation status

| Requirement | Current evidence/status |
|---|---|
| Browse/search/filter providers | MVC home page calls `GET /api/resources`; name/specialty search and date-based availability supported |
| Create booking and view own bookings | MVC booking pages call API with bearer token |
| Cancellation rule | Service rejects cancellation within 24 hours |
| Conflict prevention | Overlap query plus SQL filtered unique index for exact fixed slots |
| Admin CRUD and approval/rejection | Provider management and appointment review screens call role-protected API endpoints |
| Admin calendar | Date ordered appointment list; no month/week calendar UI |
| Server validation | Data annotations and booking rule checks; coverage should be reviewed |
| Authorization | JWT roles on API, cookie roles on MVC routes |
| Seed data | Twenty provider records; two static demo accounts |
| ASP.NET Identity | Identity users and roles are persisted by the API; MVC uses cookie auth carrying the API JWT, not the full Identity UI workflow |
| EF Code First migrations | Initial migration included; Compose applies migrations on API startup |
| Docker Compose | Local MVC/API/SQL Server definitions included; team must run them |
| Azure deployment | API and MVC images pushed to ACR. App Service provisioning blocked by subscription quota. Azure SQL and live telemetry remain unverified. |
| Tests | 21 rule unit tests pass with `dotnet test CampusClinic.sln`; local concurrent requests to one SQL-backed slot returned 201 and 409 |

## 3. Architecture

The MVC application owns browser routes, Razor views, and a typed `ClinicApiClient`. The API owns catalog and booking operations, authorization, service rules, and persistence. The API uses dependency injection to supply `ClinicDbContext` and `BookingService`. The database is SQL Server. The MVC app requests a token from `/api/auth/token`, stores it in its authenticated cookie claims, and attaches it as a Bearer token for protected API requests.

```mermaid
flowchart LR
  U[Member or admin browser] --> MVC[ASP.NET Core MVC + Razor]
  MVC -->|POST credentials| API[ASP.NET Core WebAPI]
  API -->|JWT| MVC
  MVC -->|Bearer JWT, provider and booking requests| API
  API --> S[Booking service]
  S --> EF[EF Core]
  EF --> SQL[(SQL Server)]
```

**Authentication limitation:** the API token endpoint validates persistent ASP.NET Identity users and roles. The MVC sign-in bridge is custom cookie authentication and does not use the full Identity UI workflow. Demo accounts are seeded for classroom use and must be changed before a public deployment.

## 4. Data model

`Doctor` contains an identifier, display name, specialty, location, and active flag. `Appointment` contains a doctor foreign key, member email, start/end times, status, and creation time. The current code restricts bookings to 30-minute slots starting on a half-hour boundary. Pending and approved bookings are treated as blocking. Rejected and cancelled records release a slot.

The API checks for overlaps before inserting. A filtered SQL unique index over `(DoctorId, StartsAt)` for Pending/Approved records acts as the final atomic guard. This approach depends on the fixed slot rule: if arbitrary appointment durations or start times are introduced, an exact-start unique index is insufficient and the concurrency design must change.

## 5. API summary

| Verb and route | Purpose | Access |
|---|---|---|
| `POST /api/auth/token` | Issue demo JWT | Public |
| `GET /api/resources?search=` | Search active providers | Public |
| `GET /api/resources/{id}` | Provider detail | Public |
| `POST /api/bookings` | Request appointment | Member |
| `GET /api/bookings/mine` | List caller appointments | Member |
| `DELETE /api/bookings/{id}` | Cancel own appointment | Owner |
| `POST /api/admin/bookings/{id}/approve` | Approve request | Admin |
| `POST /api/admin/bookings/{id}/reject` | Reject request | Admin |
| `GET /api/admin/bookings` | List appointments | Admin |
| `GET /api/admin/calendar?from=&to=` | Appointments in date range | Admin |
| `POST/PUT/DELETE /api/admin/resources` | Provider management API | Admin |

Example token request: `POST /api/auth/token` with `{"email":"member@campus.edu","password":"<configured demo password>"}`. A successful response includes `access_token`, `token_type`, `expires_in`, and `role`. Protected calls send `Authorization: Bearer <access_token>`.

Example booking request: `POST /api/bookings` with `{"doctorId":1,"startsAt":"2026-12-10T09:00:00","endsAt":"2026-12-10T09:30:00"}`. A successful request returns 201; an unavailable slot returns 409 with a message.

## 6. Validation, authorization, and error handling

Request DTOs validate required values. Booking rules reject past starts, nonpositive windows, and unsupported appointment durations. MVC routes use authentication cookies and role checks; API routes use signed JWTs. A caller can only cancel an appointment associated with their email. Admin endpoints require the Admin role. Invalid booking requests return client errors, and conflicts return 409.

Before submission, the team should exercise unauthenticated and wrong-role requests in Postman and record the observed 401/403 responses. The report must not claim these observations until tested against the running API.

## 7. Testing strategy

`CampusClinic.Tests` contains 21 unit cases for valid and invalid booking windows, fixed-slot duration, blocking statuses, interval overlap boundaries, and cancellation notice. On December 8, 2026, `dotnet test CampusClinic.sln` passed all 21 tests. A separate local Docker/SQL Server check sent two requests simultaneously for one provider and slot; one returned 201 Created and the other 409 Conflict. The current unit tests do not prove database concurrency, MVC role enforcement, or migration behavior; the SQL race result is a manual integration check and should be demonstrated live.

## 8. Local deployment and operations

`docker-compose.yml` describes SQL Server, API, and MVC containers. The SQL Server password and JWT signing key come from a developer `.env` file excluded by `.gitignore`. The team should copy `.env.example`, use unique local secrets, and run `docker compose up --build`. Compose applies the checked-in EF Core migration at API startup. This provides local reproducibility only. It does not constitute the required Azure deployment.

### Azure readiness and deployment blocker

Both Linux images were built with Docker and pushed to `campusclinic77711.azurecr.io`. Both pushes returned image digests, and the Azure CLI listed `campusclinic-api` and `campusclinic-mvc`. Azure reported a Canada Central B1 limit of zero, rejected App Service plan creation, and reported that the student subscription was ineligible for a quota increase. The demo uses local Docker Compose. The earlier lab accommodation is the model for this fallback. Its application to the final project remains subject to instructor approval.

### Deployment procedure for an eligible subscription

1. Create two Linux container Web Apps on one eligible App Service plan. Select the corresponding ACR image for each app. Grant both app managed identities pull access to the registry and configure App Service to use those identities.
2. Create an Azure SQL database named `CampusClinic`. Configure database access for the API app and use an encrypted connection. The MVC app calls the API over HTTPS.
3. In API App Service settings, set `ConnectionStrings__Clinic`, `Jwt__SigningKey`, `Identity__DemoPassword`, and `Database__ApplyMigrations=true`. Use fresh secrets. Startup applies EF Core migrations and initializes demo data. Set `Api__BaseUrl` in the MVC app to the API's actual HTTPS hostname.
4. Configure container port `8080` for both apps. Set `APPLICATIONINSIGHTS_CONNECTION_STRING` on both and use distinct `OTEL_SERVICE_NAME` values. Enable HTTPS-only for both web apps.
5. Open API `/health` and the MVC homepage. Run a booking and verify its persistence, then check Application Insights for requests and booking operation logs. These cloud verification steps remain pending.

## 9. Limitations and future work

The admin calendar is a date-ordered list. MVC uses a custom cookie sign-in over API-side ASP.NET Identity. App Service hosting, Azure SQL, and live Application Insights telemetry remain unverified. The simultaneous local booking check used SQL Server. Supporting arbitrary overlapping appointment intervals would require a different database concurrency strategy.

## 10. AI disclosure

ChatGPT was used to help scaffold code and documentation and suggest test cases. The team reviewed and adapted the generated content. Each member must be able to explain the code they present. Update this statement to accurately reflect the tools and actual contribution history.

## References

Add the course materials and official Microsoft documentation actually consulted in IEEE format. Do not cite documentation that the team did not use.

## Evidence to attach before submission

- [ ] Final architecture diagram and ERD
- [ ] `dotnet test` output and test count
- [ ] Postman authorization and conflict screenshots
- [ ] Docker Compose startup and demo screenshots
- [ ] Azure quota error and subscription ineligibility screenshots
- [ ] ACR portal or terminal screenshot showing both repositories
- [ ] Verified Git history with all three members' contributions
