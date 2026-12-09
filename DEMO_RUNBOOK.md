# Demo and defense runbook (15 minutes)

## Before the presentation

- Start Docker Desktop, then run `docker compose up --build` and wait for SQL Server, API, and MVC to start.
- Open `http://localhost:5000/` and `http://localhost:5001/health`. Confirm 20 providers appear and API health is `ok`.
- Prepare one future half-hour slot at least 24 hours away. Use two browser sessions if available.
- Keep the ACR repository listing and Azure quota rejection handy. Both images reached ACR. The live demo runs locally.

## Suggested sequence

1. **0:00–2:00 — Architecture.** Show MVC → API → EF Core/SQL Server. Explain that MVC does not access the catalog or booking database directly.
2. **2:00–5:00 — Member flow.** Search providers, sign in as `member@campus.edu`, request a 30-minute slot, and show Pending in My appointments.
3. **5:00–7:00 — Conflict guard.** Pick a fresh slot. Send two authenticated API booking requests for that same slot concurrently. Show the expected pair of responses, 201 and 409, and explain how the SQL unique filtered index guards against the race.
4. **7:00–9:00 — Admin flow.** Sign in as `admin@campus.edu`, review the pending appointment, approve or reject it, and show the calendar list.
5. **9:00–10:00 — Authorization.** Show that the admin page requires the Admin role and booking endpoints require a JWT. If demonstrating Postman, omit the bearer token for a 401 and use a Member token against admin route for 403.
6. **10:00–12:00 — Rules and tests.** Run `dotnet test CampusClinic.sln` and explain tested conflict overlap, allowed slot duration, and cancellation notice.
7. **12:00–15:00 — Azure readiness.** Show both ACR repositories and the quota rejection. Walk through the remaining App Service, Azure SQL, and Insights setup using section 8 of the report. State that the cloud runtime checks remain pending.

## Defense questions to rehearse

- Why use both MVC and WebAPI? Which project owns persistence?
- How does MVC obtain and send the JWT?
- Why is the database unique index needed if the service checks for conflicts?
- What does the filtered index allow after a booking is cancelled or rejected?
- How do the seeded ASP.NET Identity accounts in the API connect to the MVC sign-in flow?
- How would you deploy the containers and keep SQL credentials out of source control?
