# Hotel Management System — REST API

A production-grade ASP.NET Core REST API for managing hotels, rooms, guests, managers, and reservations across multiple properties. Built as a portfolio project to demonstrate Clean Architecture, JWT role-based authorization, EF Core, and disciplined backend engineering.

> **Note:** This is a learning project, not a production system. It exists to demonstrate architectural thinking, problem-solving, and end-to-end .NET development.

---

## 🚀 Live Demo

**API + Swagger UI:** http://achi-hms-api.runasp.net/swagger

**Demo credentials (Admin role):**
```
Username: admin
Password: Admin@HMS2026!
```

You can also self-register as a Guest via `POST /api/auth/register-guest` to test guest-level endpoints.

> Hosted on free-tier MonsterASP.NET — first request after inactivity may take a few seconds to wake up.

---

## 🛠️ Tech Stack

**Backend**
- ASP.NET Core 9 (Web API)
- Entity Framework Core 9 with MS SQL Server
- ASP.NET Core Identity (with EF Core)
- JWT Bearer authentication
- Mapster (object-to-object mapping)
- Serilog (structured logging, file + console sinks)
- Swashbuckle / Swagger (OpenAPI documentation with JWT auth integration)

**Architecture / Patterns**
- Clean Architecture (4 layers: Domain · Application · Infrastructure · API)
- Generic Repository pattern with pagination, dynamic filtering, sorting, and eager-loading
- Dependency Injection throughout
- Custom middleware for centralized error handling
- Domain exception hierarchy mapped to HTTP responses

---

## 🏗️ Architecture

```
HMS.Domain          → Entities, domain types (no external dependencies)
HMS.Application     → Services, DTOs, Interfaces, Common (exceptions, response wrappers)
HMS.Infrastructure  → EF Core, Repositories, Persistence (AppDbContext, Migrations)
HMS.API             → Controllers, Middleware, Extensions, Program.cs
```

The **Domain** layer is the innermost ring — it has zero dependencies on EF Core, ASP.NET Core, or any infrastructure concern. Business logic lives in **Application** services. **Infrastructure** implements interfaces defined in Application (repositories, persistence). The **API** layer is just the HTTP delivery mechanism.

---

## 🔑 Key Features

- **Role-based authorization** with three roles: `Admin`, `Manager`, `Guest`. Per-endpoint authorization enforced down to controller-action level.
- **Reservation lifecycle** — create, update, cancel reservations with multi-room support via a `ReservationRoom` join entity.
- **Generic repository base** (`Repository<T>`) — pagination, dynamic filtering predicates, sorting by property name, dynamic eager-loading via `includeProperties`, and `AsNoTracking` option for read-only queries. Eliminates repetitive query code across services.
- **Centralized error handling** — custom middleware maps domain exceptions (`NotFoundException`, `BadRequestException`, `ForbidException`) to consistent HTTP responses, all wrapped in a `CommonResponse<T>` envelope for predictable API consumption.
- **Self-documenting API** — Swagger / OpenAPI integrated with JWT bearer auth, XML documentation comments, and request/response examples via `Swashbuckle.AspNetCore.Filters`.
- **Structured logging** — Serilog with JSON file sink, request logging middleware, log enrichment with machine name and thread ID.
- **Auto-migration on startup** — custom `UseDbAutoUpdate` extension applies pending EF Core migrations automatically.
- **Admin bootstrap** — first run with no admins seeds an admin user from configuration; idempotent on subsequent runs.

---

## 🐛 Engineering Challenges Solved

A few of the non-trivial issues worked through during development:

- **Primary-key seed conflicts** — initial seeded hotels collided with auto-generated identity values; resolved by switching to explicit ID assignment in seed data and configuring identity-insert behavior.
- **GUID auto-generation for non-default identity columns** — required configuring EF Core to generate values client-side for specific columns where the database default wasn't applicable.
- **Admin bootstrap chicken-and-egg** — `register-admin` endpoint requires existing Admin role, which means the first admin can't be created via the API. Resolved with a startup-time `UseAdminBootstrap` extension that creates an admin from config if none exists.
- **Secret management** — JWT secret was originally committed to `appsettings.json`. Cleaned up to use `appsettings.Development.json` (gitignored) for local dev and `appsettings.Production.json` (gitignored, deployed via WebDeploy) for production.

---

## 📦 API Endpoints (overview)

| Group | Endpoints | Auth |
|---|---|---|
| Auth | `POST /api/auth/login`, `POST /api/auth/register-guest` | Public |
| Auth | `POST /api/auth/register-manager`, `POST /api/auth/register-admin` | Admin |
| Hotels | `GET / POST / PUT / DELETE /api/hotels` | Mixed (Admin write, public read) |
| Guests | `GET / POST / PUT / DELETE /api/guests` | Admin / Manager |
| Reservations | `GET / POST / PUT / DELETE /api/reservations` | Authenticated |

Full Swagger documentation: see the **Live Demo** link above.

---

## 💻 Running Locally

### Prerequisites
- .NET 9 SDK
- MS SQL Server (LocalDB, Express, or full)
- Visual Studio 2022 / 2026 or VS Code with C# extension

### Setup

1. Clone the repo:
   ```bash
   git clone https://github.com/Achi-Simonishvili/FinalProjects-2---HMS.git
   cd FinalProjects-2---HMS
   ```

2. Create `HMS.API/appsettings.Development.json` with your local config:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=HMS;Trusted_Connection=True;TrustServerCertificate=True"
     },
     "JwtSettings": {
       "Secret": "any-random-string-at-least-32-chars-long-for-dev",
       "Issuer": "hms-api",
       "Audience": "hms-api-client",
       "ExpiryMinutes": 60
     },
     "AdminBootstrap": {
       "UserName": "admin",
       "Password": "Admin@HMS2026!",
       "Email": "admin@hms.local",
       "FullName": "Local Admin"
     }
   }
   ```

3. Run the API:
   ```bash
   cd HMS.API
   dotnet run
   ```

4. Migrations apply automatically on startup. Open `https://localhost:7XXX/swagger` (port shown in console output).

---

## 📁 Project Structure

```
.
├── HMS.API/                     ASP.NET Core entry point, controllers, middleware
│   ├── Controllers/             AuthController, HotelsController, GuestsController, ReservationsController
│   ├── Extensions/              AppExtensions (DB auto-update, admin bootstrap)
│   ├── Middleware/              ErrorHandlingMiddleware
│   └── Program.cs
│
├── HMS.Application/             Use cases, services, DTOs, interfaces
│   ├── Common/                  CommonResponse<T>, custom exceptions
│   ├── DTOs/                    Request/response shapes per resource
│   ├── Interfaces/              Repository + service contracts
│   └── Services/                AuthService, HotelService, ReservationService, etc.
│
├── HMS.Domain/                  Pure domain entities (no dependencies)
│   └── Entities/                ApplicationUser, Hotel, Room, Guest, Manager, Reservation, ReservationRoom
│
└── HMS.Infrastructure/          EF Core, repositories, persistence
    ├── Migrations/              Initial, AddGuestIdToUser, SeedData
    ├── Persistence/             AppDbContext, AppDbContextFactory
    └── Repositories/            RepositoryBase + per-entity repositories
```

---

## 📄 License

This is a portfolio / learning project. Feel free to read the code for ideas, but it's not intended for production use.

---

## 👤 Author

**Archil Simonishvili**
[GitHub](https://github.com/Achi-Simonishvili) · [LinkedIn](https://linkedin.com/in/archil-simonishvili-47340017b)
