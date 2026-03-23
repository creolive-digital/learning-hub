# Solution Architecture Document
## Creolive Digital — Learning Hub

**Document Version:** 1.0
**Date:** 2026-03-22
**Prepared by:** Solution Architecture (Creolive Digital)
**Status:** Draft

---

## 1. Architecture Overview

Creolive Digital Learning Hub follows a **Decoupled Architecture** — Angular frontend communicates with ASP.NET Core Web API backend via RESTful APIs secured with JWT authentication.

```mermaid
graph TB
    subgraph Client["Client Layer"]
        B[Browser]
    end

    subgraph Frontend["Frontend — Angular"]
        A[Angular App<br/>TypeScript + SCSS]
        A --> PUB[Public Module]
        A --> ADM[Admin Module]
        A --> SHR[Shared Module]
    end

    subgraph Backend["Backend — ASP.NET Core Web API"]
        API[Web API Layer]
        BLL[Business Logic Layer]
        DAL[Data Access Layer]
        API --> BLL
        BLL --> DAL
    end

    subgraph Database["Data Layer"]
        DB[(SQL Server)]
        CACHE[(Redis Cache)]
    end

    subgraph Auth["Auth"]
        JWT[JWT Token]
        ID[ASP.NET Identity]
    end

    B --> A
    A -->|HTTP REST + JWT| API
    DAL --> DB
    DAL --> CACHE
    API --> JWT
    JWT --> ID
```

---

## 2. System Layers

```mermaid
graph LR
    subgraph Presentation["Presentation Layer"]
        ANG[Angular 17+<br/>TypeScript<br/>SCSS<br/>Angular Material]
    end

    subgraph Application["Application Layer"]
        CTRL[API Controllers]
        SVC[Services]
        DTO[DTOs]
    end

    subgraph Domain["Domain Layer"]
        ENT[Entities / Models]
        REPO[Repository Interfaces]
        VAL[Validators]
    end

    subgraph Infrastructure["Infrastructure Layer"]
        EF[EF Core]
        REPO2[Repository Implementations]
        SQL[(SQL Server)]
        REDIS[(Redis)]
    end

    ANG -->|REST API Calls| CTRL
    CTRL --> SVC
    SVC --> REPO
    REPO --> REPO2
    REPO2 --> EF
    EF --> SQL
    SVC --> REDIS
```

---

## 3. Frontend Architecture — Angular

### 3.1 Angular Project Structure

```
creolive-learning-frontend/
├── src/
│   ├── app/
│   │   ├── core/                          ← Singleton services, guards, interceptors
│   │   │   ├── guards/
│   │   │   │   ├── auth.guard.ts
│   │   │   │   └── admin.guard.ts
│   │   │   ├── interceptors/
│   │   │   │   ├── auth.interceptor.ts
│   │   │   │   └── loading.interceptor.ts
│   │   │   ├── services/
│   │   │   │   ├── auth.service.ts
│   │   │   │   ├── api.service.ts
│   │   │   │   └── storage.service.ts
│   │   │   └── core.module.ts
│   │   │
│   │   ├── shared/                        ← Reusable common components
│   │   │   ├── components/
│   │   │   │   ├── navbar/
│   │   │   │   │   ├── navbar.component.html
│   │   │   │   │   ├── navbar.component.scss
│   │   │   │   │   └── navbar.component.ts
│   │   │   │   ├── footer/
│   │   │   │   │   ├── footer.component.html
│   │   │   │   │   ├── footer.component.scss
│   │   │   │   │   └── footer.component.ts
│   │   │   │   ├── breadcrumb/
│   │   │   │   │   ├── breadcrumb.component.html
│   │   │   │   │   ├── breadcrumb.component.scss
│   │   │   │   │   └── breadcrumb.component.ts
│   │   │   │   ├── loader/
│   │   │   │   │   ├── loader.component.html
│   │   │   │   │   ├── loader.component.scss
│   │   │   │   │   └── loader.component.ts
│   │   │   │   ├── comment-box/
│   │   │   │   │   ├── comment-box.component.html
│   │   │   │   │   ├── comment-box.component.scss
│   │   │   │   │   └── comment-box.component.ts
│   │   │   │   ├── pagination/
│   │   │   │   │   ├── pagination.component.html
│   │   │   │   │   ├── pagination.component.scss
│   │   │   │   │   └── pagination.component.ts
│   │   │   │   ├── alert/
│   │   │   │   │   ├── alert.component.html
│   │   │   │   │   ├── alert.component.scss
│   │   │   │   │   └── alert.component.ts
│   │   │   │   └── card/
│   │   │   │       ├── card.component.html
│   │   │   │       ├── card.component.scss
│   │   │   │       └── card.component.ts
│   │   │   ├── pipes/
│   │   │   │   ├── truncate.pipe.ts
│   │   │   │   └── time-ago.pipe.ts
│   │   │   ├── models/
│   │   │   │   ├── user.model.ts
│   │   │   │   ├── topic.model.ts
│   │   │   │   ├── lesson.model.ts
│   │   │   │   ├── blog.model.ts
│   │   │   │   └── tool.model.ts
│   │   │   └── shared.module.ts
│   │   │
│   │   ├── features/                      ← Feature modules (Public Side)
│   │   │   ├── home/
│   │   │   │   ├── home.component.html
│   │   │   │   ├── home.component.scss
│   │   │   │   ├── home.component.ts
│   │   │   │   └── home.module.ts
│   │   │   ├── learn/
│   │   │   │   ├── topic-list/
│   │   │   │   │   ├── topic-list.component.html
│   │   │   │   │   ├── topic-list.component.scss
│   │   │   │   │   └── topic-list.component.ts
│   │   │   │   ├── topic-detail/
│   │   │   │   │   ├── topic-detail.component.html
│   │   │   │   │   ├── topic-detail.component.scss
│   │   │   │   │   └── topic-detail.component.ts
│   │   │   │   ├── lesson-detail/
│   │   │   │   │   ├── lesson-detail.component.html
│   │   │   │   │   ├── lesson-detail.component.scss
│   │   │   │   │   └── lesson-detail.component.ts
│   │   │   │   └── learn.module.ts
│   │   │   ├── blog/
│   │   │   │   ├── blog-list/
│   │   │   │   │   ├── blog-list.component.html
│   │   │   │   │   ├── blog-list.component.scss
│   │   │   │   │   └── blog-list.component.ts
│   │   │   │   ├── blog-detail/
│   │   │   │   │   ├── blog-detail.component.html
│   │   │   │   │   ├── blog-detail.component.scss
│   │   │   │   │   └── blog-detail.component.ts
│   │   │   │   └── blog.module.ts
│   │   │   ├── tools/
│   │   │   │   ├── tool-list/
│   │   │   │   │   ├── tool-list.component.html
│   │   │   │   │   ├── tool-list.component.scss
│   │   │   │   │   └── tool-list.component.ts
│   │   │   │   ├── tool-detail/
│   │   │   │   │   ├── tool-detail.component.html
│   │   │   │   │   ├── tool-detail.component.scss
│   │   │   │   │   └── tool-detail.component.ts
│   │   │   │   └── tools.module.ts
│   │   │   ├── auth/
│   │   │   │   ├── login/
│   │   │   │   │   ├── login.component.html
│   │   │   │   │   ├── login.component.scss
│   │   │   │   │   └── login.component.ts
│   │   │   │   ├── register/
│   │   │   │   │   ├── register.component.html
│   │   │   │   │   ├── register.component.scss
│   │   │   │   │   └── register.component.ts
│   │   │   │   └── auth.module.ts
│   │   │   └── profile/
│   │   │       ├── profile.component.html
│   │   │       ├── profile.component.scss
│   │   │       ├── profile.component.ts
│   │   │       └── profile.module.ts
│   │   │
│   │   ├── admin/                         ← Admin Module (Protected)
│   │   │   ├── dashboard/
│   │   │   │   ├── dashboard.component.html
│   │   │   │   ├── dashboard.component.scss
│   │   │   │   └── dashboard.component.ts
│   │   │   ├── topics/
│   │   │   │   ├── topic-list/
│   │   │   │   │   ├── topic-list.component.html
│   │   │   │   │   ├── topic-list.component.scss
│   │   │   │   │   └── topic-list.component.ts
│   │   │   │   ├── topic-form/
│   │   │   │   │   ├── topic-form.component.html
│   │   │   │   │   ├── topic-form.component.scss
│   │   │   │   │   └── topic-form.component.ts
│   │   │   │   └── topics.module.ts
│   │   │   ├── lessons/
│   │   │   │   ├── lesson-list/
│   │   │   │   │   ├── lesson-list.component.html
│   │   │   │   │   ├── lesson-list.component.scss
│   │   │   │   │   └── lesson-list.component.ts
│   │   │   │   ├── lesson-form/
│   │   │   │   │   ├── lesson-form.component.html
│   │   │   │   │   ├── lesson-form.component.scss
│   │   │   │   │   └── lesson-form.component.ts
│   │   │   │   └── lessons.module.ts
│   │   │   ├── blogs/
│   │   │   │   ├── blog-list/
│   │   │   │   │   ├── blog-list.component.html
│   │   │   │   │   ├── blog-list.component.scss
│   │   │   │   │   └── blog-list.component.ts
│   │   │   │   ├── blog-form/
│   │   │   │   │   ├── blog-form.component.html
│   │   │   │   │   ├── blog-form.component.scss
│   │   │   │   │   └── blog-form.component.ts
│   │   │   │   └── blogs.module.ts
│   │   │   ├── tools/
│   │   │   │   ├── tool-list/
│   │   │   │   │   ├── tool-list.component.html
│   │   │   │   │   ├── tool-list.component.scss
│   │   │   │   │   └── tool-list.component.ts
│   │   │   │   ├── tool-form/
│   │   │   │   │   ├── tool-form.component.html
│   │   │   │   │   ├── tool-form.component.scss
│   │   │   │   │   └── tool-form.component.ts
│   │   │   │   └── tools.module.ts
│   │   │   ├── users/
│   │   │   │   ├── user-list/
│   │   │   │   │   ├── user-list.component.html
│   │   │   │   │   ├── user-list.component.scss
│   │   │   │   │   └── user-list.component.ts
│   │   │   │   └── users.module.ts
│   │   │   ├── comments/
│   │   │   │   ├── comment-list/
│   │   │   │   │   ├── comment-list.component.html
│   │   │   │   │   ├── comment-list.component.scss
│   │   │   │   │   └── comment-list.component.ts
│   │   │   │   └── comments.module.ts
│   │   │   ├── shared/
│   │   │   │   ├── admin-navbar/
│   │   │   │   │   ├── admin-navbar.component.html
│   │   │   │   │   ├── admin-navbar.component.scss
│   │   │   │   │   └── admin-navbar.component.ts
│   │   │   │   └── admin-sidebar/
│   │   │   │       ├── admin-sidebar.component.html
│   │   │   │       ├── admin-sidebar.component.scss
│   │   │   │       └── admin-sidebar.component.ts
│   │   │   └── admin.module.ts
│   │   │
│   │   ├── app-routing.module.ts
│   │   ├── app.component.html
│   │   ├── app.component.scss
│   │   ├── app.component.ts
│   │   └── app.module.ts
│   │
│   ├── assets/
│   │   ├── images/
│   │   ├── icons/
│   │   └── i18n/
│   │       ├── en.json                    ← English translations
│   │       └── si.json                    ← Sinhala translations
│   │
│   ├── environments/
│   │   ├── environment.ts
│   │   └── environment.prod.ts
│   │
│   └── styles/
│       ├── _variables.scss                ← Global SCSS variables
│       ├── _mixins.scss
│       ├── _typography.scss
│       └── styles.scss                    ← Global styles
│
├── angular.json
├── tsconfig.json
└── package.json
```

---

### 3.2 Angular Module Flow

```mermaid
graph TD
    APP[AppModule] --> CORE[CoreModule<br/>singleton services]
    APP --> SHARED[SharedModule<br/>common components]
    APP --> ROUTER[AppRoutingModule]

    ROUTER -->|public routes| FEAT[Features]
    ROUTER -->|/admin - guarded| ADMIN[AdminModule]

    FEAT --> HOME[HomeModule]
    FEAT --> LEARN[LearnModule]
    FEAT --> BLOG[BlogModule]
    FEAT --> TOOLS[ToolsModule]
    FEAT --> AUTH[AuthModule]
    FEAT --> PROFILE[ProfileModule]

    ADMIN --> DASHBOARD[DashboardComponent]
    ADMIN --> ATOPICS[TopicsModule]
    ADMIN --> ALESSONS[LessonsModule]
    ADMIN --> ABLOGS[BlogsModule]
    ADMIN --> ATOOLS[ToolsModule]
    ADMIN --> AUSERS[UsersModule]
    ADMIN --> ACOMMENTS[CommentsModule]
```

---

### 3.3 Angular Route Guards

```mermaid
sequenceDiagram
    participant U as User
    participant R as Angular Router
    participant G as AuthGuard
    participant AG as AdminGuard
    participant S as AuthService
    participant P as Page Component

    U->>R: Navigate to /admin/topics
    R->>AG: canActivate()?
    AG->>S: isLoggedIn() + isAdmin()?
    S-->>AG: false
    AG-->>R: redirect to /login
    R-->>U: Show Login Page

    U->>R: Navigate to /learn/html
    R->>G: canActivate()?
    G-->>R: true (public route)
    R->>P: Load TopicDetailComponent
    P-->>U: Show Page
```

---

## 4. Backend Architecture — ASP.NET Core Web API

### 4.1 Project Structure

```
CreoliveDigital.API/
├── Controllers/
│   ├── AuthController.cs
│   ├── TopicsController.cs
│   ├── LessonsController.cs
│   ├── BlogController.cs
│   ├── ToolsController.cs
│   ├── CommentsController.cs
│   ├── UsersController.cs
│   └── SubscriptionsController.cs
│
├── CreoliveDigital.Application/
│   ├── Services/
│   │   ├── AuthService.cs
│   │   ├── TopicService.cs
│   │   ├── LessonService.cs
│   │   ├── BlogService.cs
│   │   ├── ToolService.cs
│   │   ├── CommentService.cs
│   │   └── SubscriptionService.cs
│   ├── DTOs/
│   │   ├── TopicDto.cs
│   │   ├── LessonDto.cs
│   │   ├── BlogDto.cs
│   │   └── UserDto.cs
│   └── Interfaces/
│       ├── ITopicService.cs
│       ├── ILessonService.cs
│       └── IBlogService.cs
│
├── CreoliveDigital.Domain/
│   ├── Entities/
│   │   ├── User.cs
│   │   ├── Topic.cs
│   │   ├── Lesson.cs
│   │   ├── BlogPost.cs
│   │   ├── Comment.cs
│   │   ├── Tool.cs
│   │   ├── UserProgress.cs
│   │   └── Subscription.cs
│   └── Interfaces/
│       ├── ITopicRepository.cs
│       ├── ILessonRepository.cs
│       └── IBlogRepository.cs
│
└── CreoliveDigital.Infrastructure/
    ├── Data/
    │   ├── AppDbContext.cs
    │   └── Migrations/
    ├── Repositories/
    │   ├── TopicRepository.cs
    │   ├── LessonRepository.cs
    │   └── BlogRepository.cs
    └── Services/
        └── EmailService.cs
```

---

### 4.2 API Request Flow

```mermaid
sequenceDiagram
    participant ANG as Angular
    participant API as API Controller
    participant SVC as Service Layer
    participant REPO as Repository
    participant DB as SQL Server

    ANG->>API: GET /api/topics (+ JWT Header)
    API->>API: Validate JWT Token
    API->>SVC: topicService.GetAllAsync()
    SVC->>REPO: repository.GetAllAsync()
    REPO->>DB: SELECT * FROM Topics
    DB-->>REPO: Topics Data
    REPO-->>SVC: List<Topic>
    SVC-->>API: List<TopicDto>
    API-->>ANG: 200 OK JSON Response
```

---

### 4.3 API Endpoints Overview

```mermaid
graph LR
    subgraph Public["Public Endpoints (No Auth)"]
        P1[GET /api/topics]
        P2[GET /api/topics/:slug/lessons]
        P3[GET /api/lessons/:slug]
        P4[GET /api/blog]
        P5[GET /api/blog/:slug]
        P6[GET /api/tools]
    end

    subgraph Auth["Auth Endpoints"]
        A1[POST /api/auth/register]
        A2[POST /api/auth/login]
        A3[POST /api/auth/refresh-token]
    end

    subgraph User["User Endpoints (JWT Required)"]
        U1[GET /api/user/progress]
        U2[POST /api/user/progress]
        U3[POST /api/comments]
        U4[GET /api/user/profile]
    end

    subgraph Admin["Admin Endpoints (Admin Role)"]
        AD1[POST /api/admin/topics]
        AD2[PUT /api/admin/topics/:id]
        AD3[POST /api/admin/lessons]
        AD4[POST /api/admin/blog]
        AD5[GET /api/admin/comments]
        AD6[DELETE /api/admin/comments/:id]
        AD7[GET /api/admin/users]
    end
```

---

## 5. Database Architecture

### 5.1 Entity Relationship Diagram

```mermaid
erDiagram
    USER {
        int Id PK
        string FullName
        string Email
        string PasswordHash
        string Role
        string Language
        string SubscriptionType
        datetime CreatedAt
    }

    TOPIC {
        int Id PK
        string Name
        string Slug
        string Description
        string Icon
        string Language
        bool IsActive
    }

    LESSON {
        int Id PK
        string Title
        string Slug
        string Content
        int TopicId FK
        string Level
        bool IsPremium
        int OrderIndex
        datetime PublishedAt
    }

    BLOG_POST {
        int Id PK
        string Title
        string Slug
        string Content
        int AuthorId FK
        string Status
        string Tags
        datetime PublishedAt
    }

    COMMENT {
        int Id PK
        string Content
        int UserId FK
        int BlogPostId FK
        int LessonId FK
        bool IsApproved
        datetime CreatedAt
    }

    TOOL {
        int Id PK
        string Name
        string Description
        string HtmlContent
        bool IsActive
    }

    USER_PROGRESS {
        int Id PK
        int UserId FK
        int LessonId FK
        bool IsCompleted
        datetime LastAccessedAt
    }

    USER_BLOG_READ {
        int Id PK
        int UserId FK
        int BlogPostId FK
        datetime ReadAt
    }

    SUBSCRIPTION {
        int Id PK
        int UserId FK
        string Plan
        datetime StartDate
        datetime EndDate
        string Status
    }

    USER ||--o{ USER_PROGRESS : tracks
    USER ||--o{ USER_BLOG_READ : reads
    USER ||--o{ COMMENT : writes
    USER ||--o| SUBSCRIPTION : has
    TOPIC ||--o{ LESSON : contains
    LESSON ||--o{ USER_PROGRESS : tracked_by
    LESSON ||--o{ COMMENT : has
    BLOG_POST ||--o{ COMMENT : has
    BLOG_POST ||--o{ USER_BLOG_READ : read_by
    USER ||--o{ BLOG_POST : authors
```

---

## 6. Authentication Flow

```mermaid
sequenceDiagram
    participant U as User
    participant ANG as Angular
    participant API as ASP.NET API
    participant ID as ASP.NET Identity
    participant DB as SQL Server

    U->>ANG: Enter email + password
    ANG->>API: POST /api/auth/login
    API->>ID: ValidateCredentials()
    ID->>DB: Check User
    DB-->>ID: User Found
    ID-->>API: Valid
    API->>API: Generate JWT + Refresh Token
    API-->>ANG: { accessToken, refreshToken }
    ANG->>ANG: Store tokens in localStorage
    ANG-->>U: Redirect to Dashboard

    Note over ANG,API: Every subsequent request
    ANG->>API: GET /api/user/progress<br/>Authorization: Bearer {token}
    API->>API: Validate JWT
    API-->>ANG: Protected Data
```

---

## 7. Deployment Architecture

```mermaid
graph TB
    subgraph Client["Client"]
        BR[Browser]
    end

    subgraph CDN["CDN / Static Hosting"]
        ANGAPP[Angular App<br/>Azure Static Web Apps]
    end

    subgraph Cloud["Azure Cloud"]
        APIAPP[ASP.NET Core Web API<br/>Azure App Service]
        SQLDB[(Azure SQL Server)]
        REDIS[(Azure Redis Cache)]
        BLOB[Azure Blob Storage<br/>Images / Files]
    end

    subgraph DevOps["CI/CD Pipeline"]
        GH[GitHub Repository]
        GHACT[GitHub Actions]
    end

    BR --> CDN
    ANGAPP -->|API Calls HTTPS| APIAPP
    APIAPP --> SQLDB
    APIAPP --> REDIS
    APIAPP --> BLOB
    GH --> GHACT
    GHACT -->|Deploy Frontend| ANGAPP
    GHACT -->|Deploy Backend| APIAPP
```

---

## 8. Security Architecture

```mermaid
graph TD
    REQ[Incoming Request] --> CORS[CORS Policy]
    CORS --> HTTPS[HTTPS Only]
    HTTPS --> RATE[Rate Limiting]
    RATE --> JWT_CHECK{Has JWT?}

    JWT_CHECK -->|No| PUBLIC{Public Route?}
    PUBLIC -->|Yes| SERVE[Serve Content]
    PUBLIC -->|No| DENY[401 Unauthorized]

    JWT_CHECK -->|Yes| VALIDATE[Validate JWT]
    VALIDATE -->|Invalid| DENY
    VALIDATE -->|Valid| ROLE{Check Role}

    ROLE -->|Admin Route + Admin Role| ADMIN_SERVE[Admin Content]
    ROLE -->|User Route + Any Role| USER_SERVE[User Content]
    ROLE -->|Role Mismatch| FORBIDDEN[403 Forbidden]
```

---

## 9. Technology Stack Summary

| Layer | Technology | Version |
|-------|-----------|---------|
| Frontend Framework | Angular | 17+ |
| Frontend Language | TypeScript | 5+ |
| Frontend Styling | SCSS + Angular Material | Latest |
| Frontend i18n | ngx-translate | Latest |
| Backend Framework | ASP.NET Core Web API | .NET 8 |
| Backend Language | C# | 12 |
| ORM | Entity Framework Core | 8 |
| Database | SQL Server | 2022 |
| Cache | Redis | Latest |
| Authentication | ASP.NET Identity + JWT | .NET 8 |
| File Storage | Azure Blob Storage | Latest |
| CI/CD | GitHub Actions | — |
| Hosting (Frontend) | Azure Static Web Apps | — |
| Hosting (Backend) | Azure App Service | — |

---

## 10. Non-Functional Architecture Decisions

| Concern | Decision |
|---------|---------|
| SEO | Angular Universal (SSR) for public pages |
| Performance | Redis caching for topics and lessons |
| Security | JWT with refresh tokens, HTTPS, CORS, rate limiting |
| Scalability | Stateless API — horizontal scaling ready |
| Maintainability | Clean Architecture — Domain, Application, Infrastructure layers |
| Multilingual | ngx-translate for Angular, language field in DB entities |
| Image Storage | Azure Blob Storage — not stored in database |

---

*This document is subject to change as technical decisions evolve. All changes should be versioned and reviewed.*
