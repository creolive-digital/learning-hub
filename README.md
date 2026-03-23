# Creolive Digital — Learning Hub

A bilingual (English / Sinhala) freemium learning platform built with **Angular 21** and **ASP.NET Core 10**.

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Frontend | Angular 21, Angular Material 21, ngx-translate, SCSS |
| Backend | ASP.NET Core 10, Clean Architecture, EF Core 10 |
| Database | SQL Server (EF Core migrations) |
| Cache | Redis |
| Auth | ASP.NET Identity + JWT (15 min) + httpOnly refresh tokens (7 days) |
| Payments | Stripe + PayHere (LKR) |

---

## Prerequisites

| Tool | Version |
|------|---------|
| Node.js | 20 LTS |
| Angular CLI | 21+ |
| .NET SDK | 10.0 |
| SQL Server | 2019+ |

---

## Quick Start

### 1. Clone the repository

```bash
git clone https://github.com/creolive-digital/learning-hub.git
cd learning-hub
```

### 2. Configure the backend

Create `backend/src/CreoliveDigital.API/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LearningHub;User ID=sa;Password=YourPassword;TrustServerCertificate=True;"
  },
  "Jwt": {
    "SecretKey": "your-secret-key-min-32-characters-long",
    "Issuer": "CreoliveDigital",
    "Audience": "CreoliveDigitalUsers",
    "AccessTokenExpiryMinutes": 15,
    "RefreshTokenExpiryDays": 7
  },
  "Redis": {
    "ConnectionString": "localhost:6379"
  }
}
```

### 3. Run the backend

```bash
cd backend
dotnet run --project src/CreoliveDigital.API
# API: http://localhost:8443
# Swagger: http://localhost:8443/swagger
```

### 4. Run the frontend

```bash
cd frontend
npm install
ng serve
# App: http://localhost:4200
```

---

## Demo Accounts

| Role | Email | Password |
|------|-------|----------|
| Admin | `admin@creolive.digital` | `Admin@12345!` |
| Contributor | `writer@creolive.digital` | `Writer@12345!` |

> Accounts are seeded automatically on first run.

---

## Project Structure

```
learning-hub/
├── frontend/                   # Angular 21 app
│   ├── src/app/
│   │   ├── core/               # Guards, interceptors, services
│   │   ├── shared/             # Components, pipes, styles
│   │   ├── features/           # home | learn | blog | tools | auth | profile
│   │   └── admin/              # Admin module (lazy-loaded)
│   └── src/assets/i18n/        # en.json | si.json
├── backend/                    # ASP.NET Core 10 Web API
│   └── src/
│       ├── CreoliveDigital.Domain/
│       ├── CreoliveDigital.Application/
│       ├── CreoliveDigital.Infrastructure/
│       └── CreoliveDigital.API/
├── docs/
│   ├── epics/
│   ├── userstories/
│   └── progress.html           # Development tracker
└── docker-compose.yml
```

---

## License

MIT — see [LICENSE](LICENSE)
