# EPIC-008: Admin Panel

**Epic ID:** EPIC-008
**Product:** Creolive Digital — Learning Hub
**Created:** 2026-03-22
**Owner:** Product Owner
**Status:** Ready for Sprint Planning
**Priority:** P1 — Operational Necessity (Platform cannot run without it)

---

## Epic Vision

A platform is only as good as the content it delivers — and content without an admin panel is just code waiting to do nothing. The Admin Panel is the operational command center of Creolive Digital. Admins and Editors create topics, write lessons, publish blog posts, manage tools, moderate comments, and oversee users. Everything is accessed at `/admin`, protected by role-based guards, and presented in a clean, information-dense interface that respects the time of the people running this platform. This is not a vanity dashboard. It is a working tool for working people.

---

## Business Value

- Without the admin panel, no content reaches users — it is the operational heartbeat of the platform
- Editor and Contributor roles scale content production beyond a single admin
- Comment moderation protects brand reputation
- User management enables premium access control (subscription assignment)
- Admin analytics provide the data needed to make product decisions

---

## Scope

### In Scope
- Admin dashboard with content and user overview statistics
- Topic management: create, edit, delete, activate/deactivate
- Lesson management: create, edit, reorder, delete, publish/unpublish
- Blog post management: create, edit, delete, publish/draft
- Tool management: create, edit, activate/deactivate
- User management: view users, change roles, activate/deactivate accounts
- Comment moderation: approve, delete, bulk actions
- Contributor request management: view, approve, reject submissions
- Admin sidebar + navbar layout
- Role-based access: Admin full access; Editor limited to content (no user management)

### Out of Scope
- Subscription / payment management (EPIC-009)
- Rich text editor integration details (assumed TinyMCE or Quill — specific implementation decisions in tech spike)
- Analytics / reporting beyond basic counts (future phase)

---

## User Stories

### US-008.1 — Admin Dashboard Overview
**As an** admin,
**I want** a dashboard that shows the current state of the platform at a glance,
**So that** I can start each workday knowing what needs attention.

**Acceptance Criteria:**
- [ ] Route: `/admin` (redirects to `/admin/dashboard`)
- [ ] Protected by `AdminGuard` — non-admin users see `403` or redirect to home
- [ ] Stat cards (Admin Data Card from design-system.md):
  - Total Users (all roles)
  - Total Published Topics
  - Total Published Lessons
  - Total Published Blog Posts
  - Active Tools
  - Pending Comments (awaiting moderation)
  - Pending Contributor Requests
- [ ] "Recent Activity" feed: last 10 actions (new user registrations, published posts, submitted comments)
- [ ] Quick action buttons: "New Topic", "New Blog Post", "New Tool"
- [ ] Stats fetched from API — not hardcoded
- [ ] API: `GET /api/admin/dashboard` returns all counts in one call

---

### US-008.2 — Topic Management
**As an** admin or editor,
**I want** to create, edit, and manage learning topics,
**So that** learners always have fresh, well-organized content to explore.

**Acceptance Criteria:**
- [ ] Route: `/admin/topics`
- [ ] Table of all topics: Name, Slug, Language, Lesson Count, Status (Active/Inactive), Last Updated, Actions
- [ ] "New Topic" button opens topic form page at `/admin/topics/new`
- [ ] Topic form fields: Name, Slug (auto-generated from name, editable), Description (rich text), Language (English/Sinhala), Category, Difficulty, Icon (select from preset icon list), Active toggle
- [ ] Slug auto-generated from Name on input blur; editable; uniqueness validated on save
- [ ] Edit: pre-populated form at `/admin/topics/:id/edit`
- [ ] Deactivate: sets `IsActive = false`; topic hidden from public listing
- [ ] Delete: only allowed if topic has zero lessons; confirmation dialog required
- [ ] API: `GET /api/admin/topics`, `POST /api/admin/topics`, `PUT /api/admin/topics/:id`, `DELETE /api/admin/topics/:id`

---

### US-008.3 — Lesson Management
**As an** admin or editor,
**I want** to create, edit, and order lessons within topics,
**So that** learners follow a coherent learning path.

**Acceptance Criteria:**
- [ ] Route: `/admin/lessons` — shows all lessons across all topics with topic filter
- [ ] From topic detail in admin: "Manage Lessons" shows only that topic's lessons
- [ ] Lesson list shows: OrderIndex, Title, Topic, Level, Free/Premium, Status, Actions
- [ ] Drag-and-drop reordering of lessons within a topic (updates `OrderIndex` on drop)
- [ ] "New Lesson" button opens lesson form at `/admin/lessons/new`
- [ ] Lesson form fields: Title, Slug (auto-generated), Topic (dropdown), OrderIndex, Difficulty Level, IsPremium toggle, Language, Content (rich text editor), Published toggle
- [ ] Rich text editor: TinyMCE or Quill — supports headings, code blocks, images (uploaded to Azure Blob), lists, links
- [ ] Image upload in editor: files go to Azure Blob Storage; URL inserted into content
- [ ] Content auto-saved as draft every 60 seconds (or "Save Draft" button)
- [ ] Edit: pre-populated form at `/admin/lessons/:id/edit`
- [ ] Delete: confirmation dialog; cascade-deletes associated `UserProgress` records
- [ ] API: `GET /api/admin/lessons`, `POST /api/admin/lessons`, `PUT /api/admin/lessons/:id`, `DELETE /api/admin/lessons/:id`, `PUT /api/admin/lessons/reorder` (batch OrderIndex update)

---

### US-008.4 — Blog Post Management
**As an** admin or editor,
**I want** to create and manage blog posts with a full draft/publish workflow,
**So that** content can be prepared and reviewed before going live.

**Acceptance Criteria:**
- [ ] Route: `/admin/blogs`
- [ ] Table of all posts: Title, Author, Category, Status (Draft/Review/Published), Published Date, Actions
- [ ] Filter by: Status, Category, Author, Language
- [ ] "New Post" button opens blog form at `/admin/blogs/new`
- [ ] Blog post form fields: Title, Slug (auto-generated), Featured Image (upload to Azure Blob), Category (dropdown), Tags (multi-select chip input), Language, Content (rich text editor), Status (Draft/Review/Published), Author (defaults to logged-in user, Admin can change)
- [ ] "Publish" button changes Status to Published and sets `PublishedAt = now`
- [ ] "Unpublish" reverts to Draft status
- [ ] Contributors see a "Submit for Review" button (not "Publish") — covered in EPIC-010
- [ ] Auto-save as draft every 60 seconds
- [ ] Edit: pre-populated form at `/admin/blogs/:id/edit`
- [ ] Delete: confirmation dialog; cascades to comments and read records
- [ ] API: full CRUD at `/api/admin/blog`

---

### US-008.5 — Tool Management
**As an** admin,
**I want** to add and manage browser-based tools without developer involvement,
**So that** the tools catalogue grows without code deployments.

**Acceptance Criteria:**
- [ ] Route: `/admin/tools`
- [ ] Table of all tools: Name, Slug, Status (Active/Inactive), Actions
- [ ] "New Tool" button opens tool form at `/admin/tools/new`
- [ ] Tool form fields: Name, Slug (auto-generated), Description, Icon (select from preset), HTML Content (plain HTML textarea — not rich text), Active toggle, Display Order
- [ ] HTML content preview: "Preview Tool" button opens the tool HTML in a sandboxed iframe modal
- [ ] Server-side HTML sanitization applied on save
- [ ] Deactivate: hides tool from public listing instantly
- [ ] Delete: confirmation dialog
- [ ] API: full CRUD at `/api/admin/tools`

---

### US-008.6 — User Management
**As an** admin,
**I want** to view and manage user accounts and their roles,
**So that** I can promote trusted contributors to editors and revoke problem accounts.

**Acceptance Criteria:**
- [ ] Route: `/admin/users` — Admin role only (Editors cannot access)
- [ ] Searchable table: Name, Email, Role, Registration Date, Subscription Type, Status (Active/Locked)
- [ ] Filter by: Role, Subscription Type, Status
- [ ] View user detail (read-only): name, email, registration date, subscription status, comment count, login history (last login date)
- [ ] Change role: Admin can change any user's role via dropdown (except their own Admin role — safety guard)
- [ ] Activate / Deactivate account (locked users cannot log in)
- [ ] Assign Premium subscription manually (for manual offline payments or gifting)
- [ ] No ability to see or reset user passwords — security boundary
- [ ] API: `GET /api/admin/users`, `PUT /api/admin/users/:id/role`, `PUT /api/admin/users/:id/status`, `PUT /api/admin/users/:id/subscription`

---

### US-008.7 — Comment Moderation
**As an** admin,
**I want** to review and moderate all user comments,
**So that** the platform community remains respectful and spam-free.

**Acceptance Criteria:**
- [ ] Route: `/admin/comments`
- [ ] Default view: Pending (unapproved) comments
- [ ] Tabs: Pending / Approved / All
- [ ] Table columns: Author, Comment Preview (first 100 chars), Content Type (Blog/Lesson), Content Title, Submitted Date, Actions
- [ ] Approve action: single click; comment immediately visible on public page
- [ ] Delete action: confirmation dialog; hard delete
- [ ] Bulk select + bulk approve / bulk delete
- [ ] Filter by: content type, date range, author
- [ ] Comment count badge on the sidebar nav item reflects pending count
- [ ] Auto-approval setting toggle (per content type): "Blog Comments: Auto-Approve ON/OFF"
- [ ] API: as defined in EPIC-005 US-005.5

---

### US-008.8 — Admin Layout (Sidebar + Navbar)
**As an** admin user,
**I want** a consistent, professional admin layout,
**So that** I can navigate efficiently between all admin sections without losing context.

**Acceptance Criteria:**
- [ ] Admin layout is completely separate from the public site layout
- [ ] Left sidebar: `--blue-900` background (`#091440`), Creolive logo at top
- [ ] Sidebar nav items: Dashboard, Topics, Lessons, Blog Posts, Tools, Users, Comments, Contributor Requests, (Subscriptions — EPIC-009)
- [ ] Active nav item: `--blue-700` background, `--grey-0` text, `3px solid --lime-500` left border
- [ ] Sidebar collapsible to icon-only mode on desktop (persists state in localStorage)
- [ ] Top navbar: admin user name, avatar, "View Site" link (opens public site in new tab), Logout button
- [ ] Pending item badges: Comments (pending count), Contributor Requests (pending count)
- [ ] Mobile: sidebar replaces with a hamburger-triggered slide-over drawer
- [ ] Admin is only accessible via `/admin/**` — public routes not affected

---

## Dependencies

| Dependency              | Type     | Notes                                               |
|-------------------------|----------|-----------------------------------------------------|
| EPIC-001                | Internal | Scaffold, design tokens, shared components          |
| EPIC-002                | Internal | Admin/Editor roles and guards                       |
| Azure Blob Storage      | Infra    | Required for image/file uploads in lesson and blog forms |
| Rich text editor (TinyMCE/Quill) | Library | Technical spike recommended before sprint planning |

---

## Definition of Done

- [ ] All user stories acceptance criteria checked
- [ ] Full topic → lesson → publish flow tested end-to-end (create topic, add lessons, publish, verify on public site)
- [ ] Blog post create → publish → visible on `/blog` verified
- [ ] Tool create → activate → visible on `/tools` verified
- [ ] Comment moderation: pending comment → approve → visible on public page verified
- [ ] User role change tested: RegisteredUser → Editor → confirm Editor can publish blog posts
- [ ] Admin guard tested: RegisteredUser navigating to `/admin` is redirected
- [ ] Editor limitation tested: Editor cannot access `/admin/users`
- [ ] Drag-and-drop lesson reorder tested: OrderIndex updated in DB; public lesson list reflects new order
- [ ] Image upload in editor: file uploads to Azure Blob; URL appears in content
- [ ] Auto-save: draft saved every 60 seconds — verified by navigating away and back

---

## Effort Estimate

| Story    | Complexity |
|----------|------------|
| US-008.1 | M          |
| US-008.2 | M          |
| US-008.3 | XL         |
| US-008.4 | L          |
| US-008.5 | M          |
| US-008.6 | M          |
| US-008.7 | M          |
| US-008.8 | L          |

**Total Epic Complexity:** Extra Large
**Suggested Sprint Allocation:** 3–4 sprints
