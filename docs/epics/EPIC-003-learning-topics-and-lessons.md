# EPIC-003: Learning Hub — Topics & Lessons

**Epic ID:** EPIC-003
**Product:** Creolive Digital — Learning Hub
**Created:** 2026-03-22
**Owner:** Product Owner
**Status:** Ready for Sprint Planning
**Priority:** P1 — Core Product Value

---

## Epic Vision

The Learning Hub is the primary reason users come to Creolive Digital. This epic delivers the complete learning experience: browsing topics, navigating ordered lessons, consuming content at the right difficulty level, and — for registered users — tracking their progress through each topic. This is the engine of the platform. It must be fast, clear, and motivating. A learner who can see they are 70% through a topic is far more likely to return than one who has no sense of where they stand.

---

## Business Value

- Delivers the core product promise: structured, accessible learning for all levels
- Progress tracking creates engagement habit loops that drive daily active users
- Free/Premium content split directly drives subscription conversion (EPIC-009)
- Redis caching on topic/lesson data ensures the most-visited pages are always fast
- SEO-friendly slug-based URLs make lessons discoverable via search engines

---

## Scope

### In Scope
- Topics listing page (all topics, filter by difficulty and language)
- Individual topic detail page (ordered lesson list with progress indicators)
- Lesson detail page (content rendering, prev/next navigation, read tracking)
- Difficulty level badges: Beginner, Intermediate, Advanced
- Free / Premium lesson gating (Premium lesson preview + upgrade prompt for non-premium users)
- Progress tracking for registered users (per-lesson read status, per-topic % complete)
- Redis caching for topic and lesson data
- Slug-based URLs for SEO
- Bilingual content structure (English / Sinhala — content authored separately)

### Out of Scope
- Admin content management for topics and lessons (EPIC-008)
- Payment/subscription for premium access (EPIC-009)
- Comment system on lessons (EPIC-005)
- Video embeds (Phase 4 per PRD)

---

## User Stories

### US-003.1 — Topics Listing Page
**As a** visitor or registered user,
**I want** to browse all available learning topics with filtering options,
**So that** I can quickly find topics relevant to my skill level and interests.

**Acceptance Criteria:**
- [ ] Page URL: `/learn`
- [ ] Displays all active topics as cards (Topic card variant from design-system.md)
- [ ] Each card shows: topic icon, title, description, lesson count, difficulty badge, free/premium mix indicator
- [ ] Filter by difficulty: All / Beginner / Intermediate / Advanced
- [ ] Filter by category: All / AI Tools / Certification Prep / Modern Tools
- [ ] Filter by language: All / English / Sinhala
- [ ] Topics with no active lessons are hidden from the public listing
- [ ] Registered users see a progress ring on each topic card they've started
- [ ] Responsive: 3-column (desktop), 2-column (tablet), 1-column (mobile)
- [ ] Empty state shown if filters return no results
- [ ] API: `GET /api/topics` with optional query params `?difficulty=&category=&language=`
- [ ] Response cached in Redis for 10 minutes

---

### US-003.2 — Topic Detail Page
**As a** visitor or registered user,
**I want** to view all lessons within a topic in their defined order,
**So that** I follow the intended learning path from start to finish.

**Acceptance Criteria:**
- [ ] Page URL: `/learn/:topic-slug`
- [ ] Page header: topic title, description, difficulty badge, total lesson count, estimated read time
- [ ] Lesson list displayed in `OrderIndex` sequence — never alphabetical
- [ ] Each lesson row shows: lesson number, title, difficulty, free/premium badge, estimated read time
- [ ] Registered users see a checkmark on completed lessons and a progress bar for the topic
- [ ] Premium lessons show a lock icon for non-premium users; clicking navigates to `/pricing`
- [ ] "Start Learning" / "Continue" button highlights the next incomplete lesson for registered users
- [ ] Breadcrumb: Home > Learn > [Topic Name]
- [ ] API: `GET /api/topics/:slug/lessons`
- [ ] `404` component shown for unknown topic slugs

---

### US-003.3 — Lesson Detail Page
**As a** learner,
**I want** to read a lesson with clear content formatting,
**So that** I can absorb the material comfortably and navigate to the next lesson without friction.

**Acceptance Criteria:**
- [ ] Page URL: `/learn/:topic-slug/:lesson-slug`
- [ ] Lesson title rendered as `h1`, styled per design-system.md typography
- [ ] Rich text content rendered (HTML from TinyMCE/Quill) with sanitization (XSS protection)
- [ ] Code blocks styled with `JetBrains Mono` font, syntax-highlighted background (`--grey-100`)
- [ ] Inline code uses `--red-700` color per design-system.md
- [ ] Breadcrumb: Home > Learn > [Topic] > [Lesson Title]
- [ ] Left sidebar (desktop): ordered lesson list for the parent topic with current lesson highlighted
- [ ] Bottom navigation: "Previous Lesson" and "Next Lesson" buttons (disabled at boundaries)
- [ ] Difficulty badge and free/premium badge displayed below title
- [ ] Estimated read time shown
- [ ] API: `GET /api/lessons/:slug`
- [ ] `404` component for unknown slugs

---

### US-003.4 — Premium Lesson Gating
**As a** product owner,
**I want** premium lessons to be visible but locked for non-premium users,
**So that** learners understand the value of upgrading without being blindsided by a paywall.

**Acceptance Criteria:**
- [ ] Guest and free RegisteredUser see premium lesson titles in the topic's lesson list (with lock icon)
- [ ] Clicking a locked lesson navigates to a preview page showing: title, description, what they'll learn — then a clear upgrade CTA ("Unlock with Premium")
- [ ] CTA button uses Accent variant (`--red-500`) with copy "Upgrade to Premium"
- [ ] `GET /api/lessons/:slug` returns `403 Forbidden` for premium lessons when user is not premium
- [ ] PremiumUser and Admin can access all lessons without restriction
- [ ] No lesson content is ever sent in the API response for unauthorized users — gating is server-side

---

### US-003.5 — Progress Tracking (Registered Users)
**As a** registered user,
**I want** my lesson completion to be tracked automatically as I read,
**So that** I can see how far I've progressed through each topic without manually marking anything.

**Acceptance Criteria:**
- [ ] When a registered user visits a lesson page, `POST /api/user/progress` is called to record the read event
- [ ] `UserProgress` record created/updated: `UserId`, `LessonId`, `IsCompleted = true`, `LastAccessedAt`
- [ ] Lesson marked as "read" immediately on page load (not requiring scroll-to-bottom)
- [ ] Topic detail page shows live progress: "X of Y lessons completed" and a progress bar (`--lime-500`)
- [ ] Topic card on the topics list shows a progress ring for started topics
- [ ] Progress data cached per-user and invalidated on new lesson completion
- [ ] Guest users see no progress UI — no tracking occurs without authentication
- [ ] API: `POST /api/user/progress` (body: `{ lessonId }`); `GET /api/user/progress` returns all completed lessons

---

### US-003.6 — Bilingual Content Support
**As a** Sinhala-speaking learner,
**I want** to browse and read lessons in Sinhala,
**So that** the language barrier does not prevent me from learning.

**Acceptance Criteria:**
- [ ] Topics and Lessons have a `Language` field (`en` / `si`)
- [ ] Language selector (toggle/dropdown) on topics listing page: "English" / "Sinhala"
- [ ] Selecting Sinhala filters topics and lessons to `language = si`
- [ ] Sinhala content rendered using `Noto Sans Sinhala` font (loaded via Google Fonts)
- [ ] Language preference stored in `localStorage` and applied on return visits
- [ ] If a topic has no Sinhala version, it is excluded from Sinhala filter results (not shown as broken)
- [ ] URL does not change for language — language is a UI filter, not a separate route in Phase 1

---

### US-003.7 — SEO for Topics and Lessons
**As a** product owner,
**I want** topic and lesson pages to be optimized for search engines,
**So that** people searching for "Claude Code tutorial" or "Microsoft Applied Skills guide" find our content.

**Acceptance Criteria:**
- [ ] All URLs use slugs (e.g., `/learn/claude-code/getting-started-with-claude`)
- [ ] Angular SSR (Angular Universal) configured for public topic/lesson pages
- [ ] Each lesson page sets dynamic `<title>` and `<meta name="description">` via `Title` and `Meta` services
- [ ] Open Graph tags set: `og:title`, `og:description`, `og:image`, `og:url`
- [ ] `robots.txt` allows crawling of `/learn/**`
- [ ] `sitemap.xml` auto-generated including all active topic and lesson URLs
- [ ] Page load under 3 seconds on 4G (Lighthouse performance >= 80 on SSR pages)

---

## Dependencies

| Dependency              | Type     | Notes                                                    |
|-------------------------|----------|----------------------------------------------------------|
| EPIC-001                | Internal | Project scaffold, design tokens, shared components       |
| EPIC-002                | Internal | Auth required for progress tracking user stories         |
| Redis                   | Infra    | Required for topic/lesson caching (US-003.1)             |
| Angular Universal (SSR) | Framework| Required for SEO (US-003.7) — adds complexity, plan accordingly |
| Admin content entry     | Internal | EPIC-008 must exist to populate topics/lessons with real content |

---

## Definition of Done

- [ ] All user stories acceptance criteria checked
- [ ] Topics listing → Topic detail → Lesson detail navigation flow works end-to-end
- [ ] Progress tracked correctly: lesson visited → progress updated → topic card shows updated %
- [ ] Premium gating tested: free user blocked at API level, not just UI
- [ ] Sinhala filter shows only Sinhala-language content
- [ ] Slug-based `404` handling tested for both topic and lesson
- [ ] Prev/Next navigation works at topic boundaries (first lesson has no Prev, last has no Next)
- [ ] Lighthouse SEO score >= 90 on a lesson page
- [ ] Redis cache verified: second request for topics hits cache (no DB query)
- [ ] XSS protection tested: injected `<script>` in lesson content is sanitized

---

## Effort Estimate

| Story    | Complexity |
|----------|------------|
| US-003.1 | M          |
| US-003.2 | M          |
| US-003.3 | L          |
| US-003.4 | S          |
| US-003.5 | M          |
| US-003.6 | M          |
| US-003.7 | L          |

**Total Epic Complexity:** Extra Large
**Suggested Sprint Allocation:** 3 sprints
