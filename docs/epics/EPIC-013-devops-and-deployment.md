# EPIC-013: DevOps & Deployment

**Epic ID:** EPIC-013
**Product:** Creolive Digital — Learning Hub
**Created:** 2026-03-22
**Owner:** Product Owner
**Status:** In Progress — Starts with EPIC-001 (CI/CD bootstrapped there; this epic extends it)
**Priority:** P0 — Operational Foundation

---

## Epic Vision

Code that doesn't ship is inventory, not product. This epic covers everything that gets Creolive Digital from a developer's laptop to a live, monitored, production-grade Azure environment. CI/CD pipelines ensure every merge to main is automatically tested and deployed. Environment separation (dev, staging, production) ensures changes are validated before they reach real users. Monitoring and alerting mean the team knows about problems before users do. Infrastructure as code means the environment can be recreated from scratch in under an hour. These are the practices that separate amateur projects from professional platforms.

---

## Business Value

- Automated deployments eliminate human error in production releases
- Staging environment enables safe QA before production exposure
- Monitoring and alerts reduce mean time to detect (MTTD) and mean time to resolve (MTTR) incidents
- Infrastructure as code enables disaster recovery and environment parity
- 99.5% uptime target met through Azure-managed services and proactive monitoring

---

## Scope

### In Scope
- Three environments: Development (local Docker), Staging (Azure), Production (Azure)
- GitHub Actions CI pipeline: lint, test, build on every PR
- GitHub Actions CD pipeline: auto-deploy to staging on merge to `main`; manual approval gate for production
- Azure infrastructure provisioning: Static Web Apps (Angular), App Service (API), Azure SQL, Redis Cache, Blob Storage
- Environment-specific configuration management (Azure Key Vault for secrets)
- Application monitoring: Azure Application Insights (backend) + Lighthouse CI (frontend)
- Uptime monitoring and alerting
- Backup strategy for Azure SQL

### Out of Scope
- Kubernetes / container orchestration (Azure App Service sufficient for Phase 1–3 scale)
- Multi-region deployment (single region in Phase 1)
- Blue-green deployments (future phase)
- Custom CDN configuration beyond Azure Static Web Apps defaults

---

## User Stories

### US-013.1 — Local Development Environment
**As a** developer,
**I want** a fully working local environment set up with a single command,
**So that** onboarding a new developer takes an hour, not a day.

**Acceptance Criteria:**
- [ ] `docker-compose.yml` at project root spins up: SQL Server, Redis, and the .NET API
- [ ] Angular development server runs with `ng serve` with API proxied via `proxy.conf.json`
- [ ] `README.md` at project root documents the exact steps for local setup
- [ ] `.env.example` file documents all required environment variables (no values — just keys)
- [ ] Database seeded with sample data on first `docker-compose up` (seed script or EF Core `HasData`)
- [ ] Hot reload works for both Angular (`ng serve`) and API (`dotnet watch run`)
- [ ] `Makefile` or `package.json` scripts provide shorthand commands: `make dev`, `make test`, `make build`

---

### US-013.2 — CI Pipeline (GitHub Actions)
**As a** tech lead,
**I want** every pull request automatically validated before merge,
**So that** broken code never reaches the main branch.

**Acceptance Criteria:**
- [ ] Workflow file: `.github/workflows/ci.yml`
- [ ] Triggers: `pull_request` targeting `main`
- [ ] Angular jobs:
  - `npm ci` (clean install)
  - `ng lint` (ESLint — zero warnings policy)
  - `ng test --watch=false --code-coverage` (Karma unit tests)
  - `ng build --configuration production` (production build check)
  - Code coverage report uploaded to PR as a comment
- [ ] .NET API jobs:
  - `dotnet restore`
  - `dotnet build --no-restore`
  - `dotnet test --no-build --verbosity normal` (xUnit tests)
  - Test results uploaded as GitHub Actions artifact
- [ ] Both jobs run in parallel
- [ ] Pipeline must be green before merge is allowed (branch protection rule)
- [ ] Failed pipeline posts a comment to the PR with job name and error summary

---

### US-013.3 — CD Pipeline — Staging Deployment
**As a** developer,
**I want** every merge to main automatically deployed to staging,
**So that** the team always has a live staging environment reflecting the latest code.

**Acceptance Criteria:**
- [ ] Workflow file: `.github/workflows/deploy-staging.yml`
- [ ] Triggers: `push` to `main` (after CI passes)
- [ ] Angular deployment: `ng build --configuration staging` → deploy to Azure Static Web Apps (staging slot)
- [ ] API deployment: `dotnet publish` → deploy to Azure App Service (staging slot)
- [ ] EF Core migrations applied automatically on API startup (`database.Migrate()` in `Program.cs` — staging only)
- [ ] Deployment status posted to the PR / commit as a GitHub Deployment
- [ ] Staging URL posted as a deployment environment link in GitHub
- [ ] Staging environment variables sourced from GitHub Secrets (prefixed `STAGING_`)

---

### US-013.4 — CD Pipeline — Production Deployment
**As a** product owner,
**I want** production deployments to require a manual approval step,
**So that** no one accidentally deploys untested code to real users.

**Acceptance Criteria:**
- [ ] Workflow file: `.github/workflows/deploy-production.yml`
- [ ] Triggers: manual `workflow_dispatch` (with optional Git tag input) OR merge to `release/*` branch
- [ ] Manual approval gate: GitHub Environments "Production" configured with required reviewers (minimum 1 approval)
- [ ] On approval: same deploy steps as staging, targeting production slots
- [ ] Production migrations: NOT auto-applied — separate manual step with confirmation (to prevent accidental schema changes)
- [ ] Production deployment notifies team via email/Slack on success or failure
- [ ] Rollback mechanism: previous App Service deployment slot is preserved for 24h; one-click swap back if needed

---

### US-013.5 — Azure Infrastructure Provisioning
**As a** DevOps engineer,
**I want** the Azure infrastructure defined as code,
**So that** the environment can be reproduced from scratch and changes are peer-reviewed.

**Acceptance Criteria:**
- [ ] Azure Bicep or Terraform files in `/infra/` folder at project root
- [ ] Resources provisioned: Azure Static Web Apps (Angular), Azure App Service Plan (Linux, B2 in prod), Azure App Service (API), Azure SQL Server + Database (S2 tier in prod), Azure Cache for Redis (Basic C1 in staging, Standard C1 in prod), Azure Blob Storage (Standard LRS), Azure Application Insights, Azure Key Vault
- [ ] Resource naming convention documented: `creolive-{env}-{resource}` (e.g., `creolive-prod-api`)
- [ ] All secrets stored in Azure Key Vault — API accesses via Managed Identity (no connection string in app config)
- [ ] `infra/README.md` documents how to deploy infrastructure from scratch
- [ ] Staging and Production are separate resource groups for isolation

---

### US-013.6 — Application Monitoring (Azure Application Insights)
**As an** operations engineer,
**I want** the API monitored for errors, slow requests, and exceptions,
**So that** I know about problems before users file support tickets.

**Acceptance Criteria:**
- [ ] Application Insights SDK integrated into ASP.NET Core API
- [ ] All unhandled exceptions automatically logged to Application Insights
- [ ] HTTP request duration tracked: slow requests (> 2s) flagged in Application Insights
- [ ] Custom telemetry events: login, subscription created, lesson published (business-level events)
- [ ] Alerts configured:
  - HTTP 5xx error rate > 1% over 5 minutes → email/SMS alert
  - Average response time > 3 seconds over 10 minutes → email alert
  - Application Insights Smart Detection for anomaly detection (enabled by default)
- [ ] Application Insights live metrics available during deployments
- [ ] Dashboard created in Azure Portal: request rate, error rate, response time, active users

---

### US-013.7 — Uptime Monitoring
**As a** product owner,
**I want** the platform's availability monitored externally,
**So that** I know if the site goes down even if the Azure monitoring itself is impaired.

**Acceptance Criteria:**
- [ ] Azure Application Insights availability tests (URL ping tests) configured for:
  - `GET /health` (API)
  - `GET /` (Angular frontend)
  - `GET /api/topics` (public API endpoint)
- [ ] Tests run every 5 minutes from 3 geographic locations
- [ ] Alert fires if availability drops below 99% over a 15-minute window
- [ ] Alert sends email to the operations team
- [ ] Uptime report available in Azure Portal (for SLA reference)
- [ ] Target: 99.5% uptime (as per PRD non-functional requirements)

---

### US-013.8 — Database Backup Strategy
**As a** business owner,
**I want** database backups configured and tested,
**So that** a data loss incident doesn't permanently destroy years of content and user data.

**Acceptance Criteria:**
- [ ] Azure SQL automated backups enabled: full backup weekly, differential daily, transaction log every 12 hours
- [ ] Point-in-time restore retention: 14 days (staging: 7 days)
- [ ] Backup storage: Geo-redundant (GRS) in production
- [ ] Restore procedure documented in `/infra/DISASTER_RECOVERY.md`
- [ ] Restore test performed at least once before public launch (restore to a test server and verify data integrity)
- [ ] Azure Blob Storage: soft delete enabled (7-day retention for accidentally deleted files)

---

## Dependencies

| Dependency              | Type     | Notes                                               |
|-------------------------|----------|-----------------------------------------------------|
| EPIC-001                | Internal | Project scaffold (CI/CD bootstrapped there, extended here) |
| Azure subscription      | External | Required for all Azure resource provisioning        |
| GitHub repository       | External | Actions, Environments, Secrets                      |
| Stripe webhook HTTPS    | External | Production API must be HTTPS for Stripe webhooks (EPIC-009) |
| SendGrid / SMTP         | External | Email service for alerts and notifications          |

---

## Definition of Done

- [ ] All user stories acceptance criteria checked
- [ ] Local environment set up from scratch by a developer who has never seen the project — documented time < 1 hour
- [ ] CI pipeline runs green on a test PR
- [ ] Staging deployment completes automatically on a merge to main
- [ ] Production deployment requires and enforces manual approval
- [ ] Azure infrastructure fully provisioned via Bicep/Terraform — no manual Azure Portal configuration
- [ ] Application Insights dashboard shows real data (request rates, errors) for staging
- [ ] Uptime alert fires in a test (API health endpoint deliberately taken down, alert received)
- [ ] Database restore tested from an automated backup
- [ ] No secrets in any committed code or GitHub Actions logs

---

## Effort Estimate

| Story    | Complexity |
|----------|------------|
| US-013.1 | M          |
| US-013.2 | M          |
| US-013.3 | M          |
| US-013.4 | M          |
| US-013.5 | L          |
| US-013.6 | M          |
| US-013.7 | S          |
| US-013.8 | S          |

**Total Epic Complexity:** Large
**Suggested Sprint Allocation:** 2 sprints (parallel to EPIC-001; extended through Phase 2)
