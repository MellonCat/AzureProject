# Project Proposal & Plan — Campus Clinic

**Course:** 420-U54-LA — Cloud Computing and Cybersecurity
**Team:** 6
**Domain:** Health/clinic appointments
**Submission:** Check with instructor about accepting this proposal after its stated November deadline.

## 1. Team and roles

| Member | Student number | Primary role |
|---|---:|---|
| Kyle Galbraith | 2432714 | DevOps and documentation |
| Luis Rodriguez | 2432060 | MVC frontend |
| Dennis Kanatselis | 2232694 | WebAPI and data |

The primary roles match member preferences. DevOps and documentation tasks will be paired and rotated because the team has limited prior experience with those areas. All members will review the complete system and participate in the defense.

## 2. Domain and scope

Campus Clinic is a student health appointment booking prototype. Members can browse and search fictional clinic providers, check provider availability for a date, request a fixed 30-minute appointment, review their bookings, and cancel more than 24 hours before the appointment. Administrators can review pending appointments, approve or reject them, and view a date-ordered calendar list. The system seeds twenty fictional providers across several specialties. It stores no diagnoses, clinical notes, payment information, or other medical records. The scope is intentionally limited to appointment scheduling.

## 3. Architecture and authentication

```mermaid
flowchart LR
  B[Browser] --> MVC[ASP.NET Core MVC + Razor]
  MVC -->|email/password| API[ASP.NET Core WebAPI]
  API -->|JWT| MVC
  MVC -->|Bearer JWT for catalog/booking| API
  API --> S[Booking service + authorization]
  S --> EF[EF Core Code First]
  EF --> SQL[(SQL Server / Azure SQL target)]
```

The MVC application owns the browser experience and calls the API through an injected typed client. The API owns provider and appointment operations and uses EF Core to persist data in SQL Server. ASP.NET Identity stores the Member and Admin users and roles; the MVC sign-in bridge obtains a JWT from the API and uses a cookie for the browser session. A filtered unique SQL index protects fixed half-hour slots from concurrent duplicates.

## 4. Updated completion plan

| Date | Milestone | Lead |
|---|---|---|
| Dec 8 | Freeze the feature scope, build and seed database, run tests, start Docker Compose | Dennis + Kyle |
| Dec 8 | Finish MVC member and admin flows; rehearse the deployed/local demo and prepare report evidence | Luis + all |
| Dec 9 | Final regression, presentation, submit implementation report and available project files | All |

The original four-week schedule was missed because implementation did not begin. This revised plan reflects the remaining time and does not claim the earlier checkpoints were met.

## 5. Azure deployment plan

| Resource | Intended service | Planned name |
|---|---|---|
| MVC host | Azure App Service (container) | `t6-clinic-mvc` |
| API host | Azure App Service (container) | `t6-clinic-api` |
| Database | Azure SQL Database | `t6-clinic-database` |
| Monitoring | Application Insights | `t6-clinic-insights` |
| Secret storage | Azure Key Vault | `t6-clinic-vault` |
| Image registry | Azure Container Registry | `t6clinicregistry` |

For deployment, the team plans to publish the MVC and API Docker images to ACR and configure separate App Services. The API will use Azure SQL; the connection string and JWT signing key will be supplied through Key Vault or App Service configuration, never source code. Application Insights will receive errors and key operations. The current workspace includes local Docker Compose only; Azure resources still need to be created and verified by the team.

## 6. Risks and mitigations

| Risk | Likelihood | Mitigation |
|---|---|---|
| Limited remaining time may leave required features or Azure deployment incomplete. | High | Freeze scope to required appointment flow; prioritize runnable local demo, tests, report, and rehearsed presentation; disclose unfinished items accurately. |
| Azure credits or service setup may block deployment. | Medium | Monitor costs, deploy only required services, stop unused resources, and keep local Compose available as a documented fallback. |
| The team has limited Docker/Azure experience. | High | Pair on deployment, follow the README in a clean environment, capture troubleshooting notes, and ensure more than one member can explain the setup. |

## 7. AI disclosure

ChatGPT assisted with organizing and wording proposal content, drafting architecture and implementation materials, scaffolding code, and suggesting test cases. The team must review, understand, verify, and adapt all generated material. Update this statement if other AI tools are used.
