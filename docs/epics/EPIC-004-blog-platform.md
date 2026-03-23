# EPIC-004: Blog Platform

**Epic ID:** EPIC-004
**Product:** Creolive Digital — Learning Hub
**Created:** 2026-03-22
**Owner:** Product Owner
**Status:** Ready for Sprint Planning
**Priority:** P1 — Core Product Value

---

## Epic Vision

The Blog section is Creolive Digital's voice — a stream of knowledge, opinion, and practical guides that drives organic discovery, builds community, and gives registered users a reason to return daily. Unlike the structured learning section, the blog is dynamic, tag-driven, and conversation-starting. It operates with its own publishing workflow: Admin publishes freely, Editors publish directly, Contributors submit for approval. Every post is an SEO asset. Every read-tracking event is a data point that helps us understand what users care about.

---

## Business Value

- Organic search traffic via long-tail SEO on blog posts
- Drives new user registrations ("Register to comment and track what you've read")
- Positions Creolive Digital as a thought leader in the digital learning space
- Read/unread tracking gives product insights into content consumption patterns
- Contributor workflow enables community-generated content at scale (Phase 3)

---

## Scope

### In Scope
- Blog listing page with category and tag filtering
- Blog post detail page with rich content rendering
- Read/Unread tracking for registered users
- Tag and category taxonomy
- Publishing status workflow (Draft / Review / Published)
- Author attribution on posts
- Open Graph and SEO meta per post
- Bilingual post support (English / Sinhala)

### Out of Scope
- Comment system on blog posts (EPIC-005 — kept separate to manage complexity)
- Admin blog management UI (EPIC-008)
- Contributor submission workflow (EPIC-010)
- Email newsletter / subscriptions (future phase)

---

## User Stories

### US-004.1 — Blog Listing Page
**As a** visitor,
**I want** to browse all published blog posts with filtering and search,
**So that** I can find articles relevant to my current interests without scrolling endlessly.

**Acceptance Criteria:**
- [ ] Page URL: `/blog`
- [ ] Displays all published blog posts as cards (Content Card variant from design-system.md)
- [ ] Each card shows: featured image, category, title, excerpt (truncated to ~120 chars), author name, published date, estimated read time, tag list
- [ ] Filter by category (dropdown or pill tabs)
- [ ] Filter by tag (clickable tag chips)
- [ ] Filter by language: English / Sinhala
- [ ] Pagination: 12 posts per page with `PaginationComponent`
- [ ] Registered users see "Read" / "Unread" indicator on each card
- [ ] Responsive: 3-up (desktop), 2-up (tablet), 1-up (mobile)
- [ ] Empty state component shown when filters return no results
- [ ] API: `GET /api/blog?category=&tag=&language=&page=&pageSize=`

---

### US-004.2 — Blog Post Detail Page
**As a** reader,
**I want** to read a full blog post with clean typography and smooth navigation,
**So that** the reading experience is comfortable and I can easily find related content after finishing.

**Acceptance Criteria:**
- [ ] Page URL: `/blog/:post-slug`
- [ ] Hero image displayed at full width below navbar
- [ ] Post title as `h1` (design-system.md `--text-4xl`, weight 700)
- [ ] Author name, publish date, estimated read time, category shown below title
- [ ] Tag list rendered as pill badges (`--blue-50` background, `--blue-600` text)
- [ ] Rich text body rendered with sanitized HTML
- [ ] Heading hierarchy within post content styled (h2, h3, h4) per design-system typography
- [ ] Code blocks: `JetBrains Mono`, `--grey-100` background, syntax-appropriate
- [ ] Inline code: `--red-700` color
- [ ] "Related Posts" section at bottom (same category, max 3 cards)
- [ ] Breadcrumb: Home > Blog > [Post Title]
- [ ] `404` component for unknown slugs
- [ ] API: `GET /api/blog/:slug` — only returns posts with `Status = Published`

---

### US-004.3 — Read / Unread Tracking
**As a** registered user,
**I want** blog posts I've read to be visually marked,
**So that** I can quickly identify new content without re-reading posts I've already seen.

**Acceptance Criteria:**
- [ ] When a registered user loads a blog post detail page, `POST /api/user/blog-reads` is called
- [ ] `UserBlogRead` record created: `UserId`, `BlogPostId`, `ReadAt = now`
- [ ] On the blog listing page, read posts show a "Read" badge/indicator (subtle, `--grey-400`)
- [ ] Unread posts show no badge (no "Unread" label — absence is the indicator)
- [ ] Guest users see no read/unread indicators — no tracking occurs
- [ ] Read state updates immediately in the UI without a page reload
- [ ] API: `POST /api/user/blog-reads` (body: `{ blogPostId }`); `GET /api/user/blog-reads` returns array of read post IDs

---

### US-004.4 — Category & Tag Taxonomy
**As a** content manager,
**I want** a structured taxonomy of categories and tags,
**So that** blog posts are organized consistently and readers can navigate by topic.

**Acceptance Criteria:**
- [ ] Categories are predefined (not user-created): e.g., "AI Tools", "Tutorials", "Industry News", "Tips & Tricks", "Case Studies"
- [ ] Tags are free-form (created by Admin/Editor at time of post creation)
- [ ] Each post has exactly one category and one-to-many tags
- [ ] Category filter on blog listing renders as pill tabs (active pill: `--blue-500` bg)
- [ ] Tag filter renders as checkboxes or toggle chips
- [ ] Clicking a tag anywhere in the app (post card, post detail) navigates to `/blog?tag=tagname`
- [ ] API: `GET /api/blog/categories` and `GET /api/blog/tags` (for filter dropdowns in admin)

---

### US-004.5 — Author Attribution
**As a** reader,
**I want** to see who wrote a post and learn a little about them,
**So that** I can follow specific authors whose writing I enjoy.

**Acceptance Criteria:**
- [ ] Each blog post displays author name and avatar (initials avatar fallback if no photo uploaded)
- [ ] Author avatar uses `--radius-full` (circle), `--blue-100` background, `--blue-700` initials
- [ ] Author name links to a filtered view: `/blog?author=author-slug` (shows all posts by that author)
- [ ] API: author data embedded in `BlogPostDto` (`authorName`, `authorAvatarUrl`)
- [ ] Multiple authors not supported in Phase 1 (one author per post)

---

### US-004.6 — Blog SEO
**As a** product owner,
**I want** every blog post page to be fully optimized for search engines,
**So that** posts on topics like "Claude Code tips" rank on Google and drive free organic traffic.

**Acceptance Criteria:**
- [ ] All blog post URLs use slugs: `/blog/how-to-use-claude-code-effectively`
- [ ] Angular SSR renders blog post pages server-side
- [ ] Dynamic `<title>`: `[Post Title] | Creolive Digital Blog`
- [ ] `<meta name="description">` uses the post excerpt (max 160 chars)
- [ ] Open Graph tags: `og:title`, `og:description`, `og:image` (post featured image), `og:type = article`
- [ ] `article:published_time` and `article:author` meta tags set
- [ ] Canonical URL set on each post
- [ ] Blog listing and post pages included in `sitemap.xml`
- [ ] `robots.txt` allows crawling of `/blog/**`

---

### US-004.7 — Bilingual Blog Posts
**As a** Sinhala-speaking reader,
**I want** to read blog posts in Sinhala,
**So that** language is not a barrier to learning.

**Acceptance Criteria:**
- [ ] `BlogPost` entity has a `Language` field (`en` / `si`)
- [ ] Blog listing language filter shows "English" / "Sinhala" options
- [ ] Sinhala posts rendered in `Noto Sans Sinhala` font
- [ ] Language preference persisted in `localStorage`
- [ ] English and Sinhala versions of a post are separate records (no translation linking in Phase 1)

---

## Dependencies

| Dependency              | Type     | Notes                                                  |
|-------------------------|----------|--------------------------------------------------------|
| EPIC-001                | Internal | Scaffold, design tokens, shared components             |
| EPIC-002                | Internal | Auth required for read-tracking user stories           |
| EPIC-008                | Internal | Admin must be able to create/publish blog posts        |
| Angular Universal (SSR) | Framework| Required for blog SEO                                  |

---

## Definition of Done

- [ ] All user stories acceptance criteria checked
- [ ] Blog listing → post detail navigation works end-to-end
- [ ] Category and tag filters work correctly (combined filters)
- [ ] Read tracking fires correctly for registered users, not for guests
- [ ] Read indicator appears on listing page after visiting a post
- [ ] Premium/Free distinction: all blog posts are free in Phase 1 — confirm no gating applied
- [ ] `404` handling tested for unknown post slugs
- [ ] Lighthouse SEO >= 90 on a post detail page (SSR)
- [ ] XSS: injected script in post content is sanitized
- [ ] Mobile responsive: post detail readable on 375px screen width

---

## Effort Estimate

| Story    | Complexity |
|----------|------------|
| US-004.1 | M          |
| US-004.2 | M          |
| US-004.3 | M          |
| US-004.4 | S          |
| US-004.5 | S          |
| US-004.6 | M          |
| US-004.7 | S          |

**Total Epic Complexity:** Large
**Suggested Sprint Allocation:** 2 sprints
