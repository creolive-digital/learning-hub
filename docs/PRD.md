# Product Requirements Document (PRD)
## Creolive Digital — Learning Hub

**Document Version:** 1.0
**Date:** 2026-03-22
**Prepared by:** Business Analysis (Creolive Digital)
**Status:** Draft

---

## 1. Product Overview

Creolive Digital Learning Hub is a dynamic, bilingual (English & Sinhala) online learning platform developed by Creolive Digital. It serves as an independent learning hub — separate from the main company website — offering tutorials, blog posts, and practical tools to learners of all levels. The platform follows a **freemium business model**, offering free content alongside paid courses and subscription plans.

---

## 2. Goals & Objectives

- Provide structured learning content on modern tools, AI platforms, and skill certifications
- Offer a blog platform with community engagement through comments
- Provide practical, browser-based tools for everyday use
- Generate revenue through paid courses and subscription plans
- Build a contributor ecosystem with admin-controlled publishing

---

## 3. Target Audience

| Segment | Description |
|--------|-------------|
| Beginners | People with no prior tech background |
| Intermediate Learners | Students and self-taught developers |
| Advanced Professionals | Working developers upskilling |
| All Levels | Platform serves all three groups |

**Primary Languages:** English, Sinhala

---

## 4. Business Model

**Freemium**

| Tier | Access |
|------|--------|
| Free (Guest) | Browse blogs, access free tutorials and tools |
| Registered (Free) | Progress tracking, read/unread status, comments |
| Premium (Paid) | Full access to paid courses and premium content |
| Subscription | Monthly/annual plan for ongoing premium access |

---

## 5. Key Features

### 5.1 Learning / Courses Section

- Organized by **Topics** (e.g., Claude Code, Codex, Antigravity, Microsoft Applied Skills, Google Skills, etc.)
- Each topic contains ordered **tutorials / lessons**
- Difficulty levels: **Beginner / Intermediate / Advanced**
- Free and Premium lessons within each topic
- Registered users can track:
  - Progress per topic (% completed)
  - Read / Unread status per lesson
- Bilingual content support (English & Sinhala)

### 5.2 Blog Section

- Separate from the Learning section
- Blog posts organized by tags and categories
- Read / Unread tracking for registered users
- **Comment system** on each blog post
  - Registered users can comment
  - Admin can moderate/delete comments
- **Publishing roles:**
  - Admin — full publish rights
  - Editor accounts — can add and publish content
  - Contributors — can submit posts, published only after admin approval
  - Guest contributors (future phase) — submit via request form

### 5.3 Tools Section

- Collection of browser-based HTML tools
- Initial tools:
  - Text Replacer
  - Image Resizer
  - Mind Relaxing Tool
- Tools available to all users (free, no login required)
- Admin can add/manage tools from the admin panel

### 5.4 User Accounts & Authentication

| Feature | Guest | Registered (Free) | Premium |
|---------|-------|-------------------|---------|
| Browse blogs | Yes | Yes | Yes |
| Browse free tutorials | Yes | Yes | Yes |
| Access paid content | No | No | Yes |
| Track progress | No | Yes | Yes |
| Read/Unread tracking | No | Yes | Yes |
| Comment | No | Yes | Yes |
| Submit contributions | No | Request only | Request only |

- Registration via email
- Social login (future consideration)
- Password reset via email

### 5.5 Admin Panel

- Separate admin area (`/admin`) protected by role-based authorization
- Admin dashboard with content overview
- Manage Topics, Tutorials, Blog Posts
- Manage Tools
- Manage Users and Roles
- Approve / Reject contributor submissions
- Moderate comments
- Manage subscription/payment records (basic)

---

## 6. Content Topics (Initial Launch)

| Topic | Category |
|-------|----------|
| Claude Code | AI Tools |
| Codex | AI Tools |
| Antigravity | Modern Tools |
| Microsoft Applied Skills | Certification Prep |
| Google Skills / Certificates | Certification Prep |
| (More topics added over time) | — |

---

## 7. Site Structure

```
Creolive Learning Hub
├── Home                        → Hero, featured topics, latest blogs, tools highlight
├── Learn
│   ├── Topics (All)            → Browse all topics with difficulty filter
│   └── Topic > Lessons         → Ordered lessons with progress tracking
├── Blog
│   ├── All Posts               → Blog listing with categories/tags
│   └── Post Detail             → Full post + comment section
├── Tools
│   ├── All Tools               → Tool listing
│   └── Tool Page               → Individual tool (runs in browser)
├── Pricing                     → Free vs Premium plans
├── About                       → About the platform / Creolive Digital
├── Contact                     → Contact form
└── Auth
    ├── Register
    ├── Login
    └── My Profile / Dashboard  → Progress, bookmarks, subscription status
```

**Admin Area:**
```
/admin
├── Dashboard
├── Topics
├── Lessons / Tutorials
├── Blog Posts
├── Tools
├── Users & Roles
├── Comments
├── Contributor Requests
└── Subscriptions
```

---

## 8. Technical Requirements

| Component | Technology |
|-----------|-----------|
| Framework | ASP.NET Core MVC (C#) |
| Database | SQL Server |
| ORM | Entity Framework Core |
| Frontend | Razor Views + Bootstrap 5 |
| Authentication | ASP.NET Core Identity |
| Rich Text Editor | TinyMCE or Quill |
| Payment (future) | Stripe or PayHere |
| Hosting | TBD (Azure / VPS) |
| Languages | English, Sinhala |

---

## 9. Database Entities (High Level)

| Entity | Key Fields |
|--------|-----------|
| User | Id, Name, Email, Role, SubscriptionType |
| Topic | Id, Name, Slug, Description, Language, Icon |
| Lesson | Id, Title, Slug, Content, TopicId, Level, IsPremium, Order |
| UserProgress | UserId, LessonId, IsCompleted, LastAccessedAt |
| BlogPost | Id, Title, Slug, Content, AuthorId, Status, PublishedAt |
| UserBlogRead | UserId, BlogPostId, ReadAt |
| Comment | Id, Content, UserId, BlogPostId/LessonId, CreatedAt, IsApproved |
| Tool | Id, Name, Description, HtmlContent, IsActive |
| Subscription | Id, UserId, Plan, StartDate, EndDate, Status |
| ContributorRequest | Id, UserId, PostDraft, Status, ReviewedBy |

---

## 10. User Roles

| Role | Description |
|------|-------------|
| Admin | Full access to all features and admin panel |
| Editor | Can create and publish content directly |
| Contributor | Can submit content, requires admin approval |
| RegisteredUser | Registered free user — tracking, comments |
| PremiumUser | Paid access to all premium content |
| Guest | Unauthenticated visitor — limited access |

---

## 11. Non-Functional Requirements

- **Performance:** Pages load under 3 seconds
- **Security:** Role-based access, HTTPS, input validation, XSS protection
- **SEO:** Slug-based URLs, meta tags, Open Graph support
- **Responsive:** Mobile-first design, works on all screen sizes
- **Scalability:** Designed to add more topics, tools, and languages easily
- **Availability:** Target 99.5% uptime

---

## 12. Out of Scope (Phase 1)

- Mobile app
- Video hosting (YouTube embed allowed)
- Live chat / messaging
- Social login
- Multi-tenant / white-label
- Guest contributor self-registration (manual request only for now)

---

## 13. Milestones (MVP First)

| Phase | Deliverables |
|-------|-------------|
| Phase 1 — MVP | Auth, Topics, Lessons (free), Blog + Comments, Tools, Admin Panel |
| Phase 2 | Premium content, Subscription/Payment, Progress Tracking |
| Phase 3 | Contributor system, Sinhala content, SEO enhancements |
| Phase 4 | Video embeds, Advanced analytics, Social login |

---

## 14. Success Metrics

- Number of registered users
- Monthly active users
- Number of published tutorials and blog posts
- Paid subscription conversion rate
- Average session duration
- Tool usage count

---

*This document is subject to change as requirements evolve. All changes should be versioned and reviewed.*
