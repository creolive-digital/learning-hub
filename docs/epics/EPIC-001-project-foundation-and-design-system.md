# EPIC-001: Project Foundation & Design System Implementation

**Epic ID:** EPIC-001
**Product:** Creolive Digital — Learning Hub
**Created:** 2026-03-22
**Owner:** Product Owner
**Status:** Ready for Sprint Planning
**Priority:** P0 — Critical Path (All other epics depend on this)

---

## Epic Vision

Before a single feature is built, the team must have a rock-solid foundation: project scaffolding, shared code structure, a functioning CI/CD pipeline, and a fully implemented design system. Without this, every subsequent epic will accumulate inconsistency debt that becomes exponentially expensive to fix. This epic is the bedrock. It ships first. Nothing else starts until it is done.

---

## Business Value

- Eliminates rework caused by inconsistent UI decisions made independently by developers
- Ensures brand identity (Creolive Digital blue, red, lime) is applied uniformly from day one
- Gives the team a shared language — design tokens, component patterns, naming conventions — that accelerates all future development
- A production-ready CI/CD pipeline means every subsequent epic ships with confidence and speed
- Sets the performance and accessibility baseline before users ever touch the product

---

## Scope

### In Scope
- Angular 17+ frontend project initialization
- ASP.NET Core Web API (.NET 8) backend project initialization with Clean Architecture structure
- SQL Server database setup and EF Core configuration
- Design system implementation in Angular (SCSS variables, Angular Material theme, global styles)
- Shared component library scaffolding (navbar, footer, card, button, alert, badge, loader, pagination)
- CI/CD pipeline setup with GitHub Actions
- Azure hosting environment provisioning (Static Web Apps + App Service)
- Environment configuration (dev / staging / prod)
- CORS, HTTPS, and baseline security headers

### Out of Scope
- Any feature-level business logic (auth, courses, blog — those are their own epics)
- Payment gateway integration
- Content population

---

## User Stories

### US-001.1 — Angular Project Scaffold
**As a** developer,
**I want** the Angular project initialized with the correct module structure (core, shared, features, admin),
**So that** all future feature modules have a consistent home and we avoid ad-hoc folder sprawl.

**Acceptance Criteria:**
- [ ] Angular 17+ project created with standalone components option evaluated and decision documented
- [ ] Folder structure matches architecture.md section 3.1 exactly
- [ ] `core/`, `shared/`, `features/`, `admin/` modules created with barrel exports
- [ ] `AppRoutingModule` configured with lazy-loaded route placeholders for all feature modules
- [ ] `environments/environment.ts` and `environment.prod.ts` configured with `apiUrl` and `appName`
- [ ] `proxy.conf.json` configured for local development API calls
- [ ] Project builds without errors (`ng build --configuration production`)

---

### US-001.2 — ASP.NET Core Web API Scaffold
**As a** developer,
**I want** the backend project initialized with Clean Architecture layers,
**So that** domain logic, application services, and infrastructure are properly separated and independently testable.

**Acceptance Criteria:**
- [ ] Four projects created: `API`, `Application`, `Domain`, `Infrastructure`
- [ ] Project references match architecture.md section 4.1
- [ ] `AppDbContext.cs` created with EF Core and SQL Server connection string from environment
- [ ] Health check endpoint `GET /health` returns `200 OK`
- [ ] Swagger/OpenAPI configured for dev environment only
- [ ] Global exception handling middleware in place (returns consistent `{ status, message, errors }` JSON)
- [ ] Logging configured (Serilog to console + file in dev, structured JSON in prod)
- [ ] Project builds and all layers compile cleanly

---

### US-001.3 — Design System SCSS Implementation
**As a** frontend developer,
**I want** the design system color tokens, typography scale, and spacing variables implemented in SCSS,
**So that** I never hardcode a hex value and the brand is always consistent.

**Acceptance Criteria:**
- [ ] `src/styles/_variables.scss` implemented with all tokens from design-system.md section 11
- [ ] `src/styles/_typography.scss` defines h1–h6, body, caption, code styles using variables
- [ ] `src/styles/_mixins.scss` includes responsive breakpoint mixins (`respond-to(md)`)
- [ ] `src/styles/_reset.scss` applies box-sizing, base font, and margin resets
- [ ] `src/styles/styles.scss` imports all partials in correct order
- [ ] Google Fonts (Inter, JetBrains Mono, Noto Sans Sinhala) loaded via `index.html`
- [ ] `prefers-reduced-motion` media query included in `_mixins.scss` as reusable mixin
- [ ] Zero hardcoded hex values in any stylesheet — linter rule enforced

---

### US-001.4 — Angular Material Theme
**As a** frontend developer,
**I want** Angular Material themed with Creolive brand palettes,
**So that** all Material components (buttons, inputs, dialogs) automatically use brand colors.

**Acceptance Criteria:**
- [ ] Custom palettes defined for blue (`#1F3FA0`), red (`#E31E24`), and lime (`#8DC63F`) as per design-system.md section 12
- [ ] `mat.define-light-theme()` applied with primary=blue, accent=red, warn=red
- [ ] Angular Material typography config uses Inter font family
- [ ] Material components render with brand colors in a visual smoke test (button, input, chip, dialog)
- [ ] No Material default purple/teal visible anywhere in the app

---

### US-001.5 — Shared Component Library
**As a** developer,
**I want** the core shared UI components built and documented,
**So that** feature teams use consistent building blocks rather than inventing their own.

**Acceptance Criteria:**
- [ ] `NavbarComponent` — responsive, with logo, nav links, auth buttons; mobile hamburger menu
- [ ] `FooterComponent` — with brand colors (navy `#152E80` background), links, copyright
- [ ] `CardComponent` — content, feature, and tool variants as per design-system.md section 8.3
- [ ] `ButtonComponent` — all 6 variants (primary, accent, secondary, ghost, danger, lime) and 5 sizes
- [ ] `BadgeComponent` — all types from design-system.md section 8.4 (including Beginner/Intermediate/Advanced/Free/Premium)
- [ ] `AlertComponent` — info, success, warning, danger variants with optional dismiss
- [ ] `LoaderComponent` — spinner and skeleton variants
- [ ] `PaginationComponent` — page number, prev/next, items-per-page
- [ ] `BreadcrumbComponent` — dynamic breadcrumb from router data
- [ ] All components pass WCAG AA contrast checks
- [ ] All components have `aria-label` or semantic HTML for screen reader support
- [ ] Focus ring (`--shadow-focus`) visible on all interactive components

---

### US-001.6 — CI/CD Pipeline
**As a** team lead,
**I want** automated build, test, and deploy pipelines configured in GitHub Actions,
**So that** every pull request is validated and every merge to main triggers a deployment without manual steps.

**Acceptance Criteria:**
- [ ] `ci.yml` — runs on every PR: lint, unit tests, build check (Angular + .NET)
- [ ] `deploy-frontend.yml` — deploys Angular to Azure Static Web Apps on merge to `main`
- [ ] `deploy-backend.yml` — deploys ASP.NET API to Azure App Service on merge to `main`
- [ ] Environment secrets stored in GitHub Secrets (never in code)
- [ ] Failed pipeline blocks merge (branch protection rule enabled)
- [ ] Build badge visible in README

---

### US-001.7 — Database Initialization
**As a** developer,
**I want** the SQL Server database initialized with EF Core migrations,
**So that** the schema can be version-controlled and applied consistently across environments.

**Acceptance Criteria:**
- [ ] `AppDbContext` registered with SQL Server provider
- [ ] Initial migration created (empty schema — entities added per feature epic)
- [ ] `dotnet ef database update` succeeds on a clean SQL Server instance
- [ ] Connection string managed via environment variables / Azure Key Vault (not appsettings.json)
- [ ] Redis connection configured for cache (used from EPIC-003 onwards)

---

### US-001.8 — Security Baseline
**As a** security-conscious product owner,
**I want** baseline security configured before any feature code is written,
**So that** security is never bolted on after the fact.

**Acceptance Criteria:**
- [ ] HTTPS enforced (HTTP redirects to HTTPS)
- [ ] CORS policy configured — only known frontend origins allowed
- [ ] Rate limiting middleware applied to all API endpoints
- [ ] Security headers set: `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `Content-Security-Policy` (baseline)
- [ ] `appsettings.json` contains no secrets or connection strings in any committed file
- [ ] `.gitignore` excludes `*.pfx`, `*.key`, `appsettings.*.json` (environment-specific overrides)

---

## Dependencies

| Dependency              | Type     | Notes                                          |
|-------------------------|----------|------------------------------------------------|
| GitHub repository       | External | Must exist before CI/CD setup                  |
| Azure subscription      | External | Required for provisioning App Service + Static Web Apps |
| SQL Server instance     | External | Dev: local Docker; Staging/Prod: Azure SQL     |
| Redis instance          | External | Dev: local Docker; Prod: Azure Redis Cache     |
| Design system.md        | Internal | Source of truth for all SCSS tokens            |
| architecture.md         | Internal | Source of truth for project structure          |

---

## Definition of Done

- [ ] All user stories in this epic have all acceptance criteria checked
- [ ] Angular app deploys to Azure Static Web Apps and loads at the provisioned URL
- [ ] ASP.NET API deploys to Azure App Service and `GET /health` returns `200 OK`
- [ ] CI pipeline runs green on a clean branch
- [ ] No hardcoded hex values in SCSS; no secrets in committed code
- [ ] Shared components reviewed by at least one other developer
- [ ] Design system visual smoke test passed (screenshot showing brand colors applied correctly)
- [ ] Accessibility check: Tab navigation works through navbar; focus rings visible

---

## Effort Estimate

| Story        | Complexity |
|--------------|------------|
| US-001.1     | M          |
| US-001.2     | M          |
| US-001.3     | S          |
| US-001.4     | S          |
| US-001.5     | L          |
| US-001.6     | M          |
| US-001.7     | S          |
| US-001.8     | S          |

**Total Epic Complexity:** Large
**Suggested Sprint Allocation:** 2 sprints (foundation sprint before feature development begins)
