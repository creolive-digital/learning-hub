# EPIC-012: SEO & Performance

**Epic ID:** EPIC-012
**Product:** Creolive Digital — Learning Hub
**Created:** 2026-03-22
**Owner:** Product Owner
**Status:** Planned — Cross-Cutting (integrated into Phase 1 & 2 sprints)
**Priority:** P1 — Non-Negotiable for a Content Platform

---

## Epic Vision

A learning platform that cannot be found is a library with locked doors. SEO and performance are not afterthoughts — they are structural requirements baked into the architecture from day one. Angular Universal (SSR) makes public content pages crawlable. Redis caching makes them fast. Structured URLs, meta tags, and a sitemap make them discoverable. Core Web Vitals compliance makes them rank. This epic ensures that every lesson and blog post Creolive Digital publishes has a real chance of being found by the learners who need it.

---

## Business Value

- Organic search traffic is free, scalable, and compounds over time — the highest-ROI distribution channel for a content platform
- Fast pages reduce bounce rate — every 1 second of load time improvement increases conversions measurably
- Core Web Vitals are a Google ranking factor — good performance directly affects search rank
- Structured data (JSON-LD) makes content eligible for rich results (FAQs, breadcrumbs, articles) in search
- A sitemap and proper `robots.txt` ensure all published content is indexed promptly

---

## Scope

### In Scope
- Angular Universal (SSR) for all public-facing pages
- Dynamic meta tags (`<title>`, `<meta name="description">`, Open Graph, Twitter Card)
- Slug-based, human-readable URLs for all content
- `sitemap.xml` generation (dynamic, auto-updated on content publish)
- `robots.txt` configuration
- Redis caching for topics, lessons, and blog post data
- Image optimization: lazy loading, correct sizing, WebP format
- Core Web Vitals optimization: LCP, CLS, FID/INP targets
- Lazy loading of Angular feature modules
- HTTP response caching headers

### Out of Scope
- Paid search / SEM campaigns
- Schema markup beyond Article and BreadcrumbList (FAQ schema — future phase)
- AMP pages (deprecated and out of scope)
- CDN configuration beyond Azure Static Web Apps defaults (advanced CDN rules — future)

---

## User Stories

### US-012.1 — Angular Universal (SSR)
**As a** search engine crawler,
**I want** to receive fully rendered HTML when requesting public pages,
**So that** content is indexable without executing JavaScript.

**Acceptance Criteria:**
- [ ] Angular Universal configured for all public routes: `/`, `/learn/**`, `/blog/**`, `/tools/**`, `/pricing`, `/about`, `/contact`
- [ ] Admin routes (`/admin/**`) and auth routes (`/login`, `/register`) remain client-side only (no SSR needed)
- [ ] SSR runs on Node.js server (Express) alongside the Angular static deployment
- [ ] `curl` on a lesson or blog post URL returns full rendered HTML including content text (not just `<app-root></app-root>`)
- [ ] Time to First Byte (TTFB) for SSR pages < 600ms from Azure hosting
- [ ] Transfer state implemented: API calls made server-side are not duplicated client-side
- [ ] Build output: `dist/browser/` (static assets) + `dist/server/` (SSR server bundle)

---

### US-012.2 — Dynamic Meta Tags
**As a** product owner,
**I want** every public page to have unique, descriptive meta tags,
**So that** search results and social media shares show accurate, compelling previews.

**Acceptance Criteria:**
- [ ] `Title` and `Meta` services from `@angular/platform-browser` used in all page components
- [ ] Default meta: `<title>Creolive Digital — Where Imagination Becomes Real</title>`
- [ ] Topic page: title = `[Topic Name] Tutorials | Creolive Digital`
- [ ] Lesson page: title = `[Lesson Title] | [Topic Name] | Creolive Digital`
- [ ] Blog post: title = `[Post Title] | Creolive Digital Blog`
- [ ] All pages: `<meta name="description">` max 160 characters, unique per page
- [ ] Open Graph tags on all pages: `og:title`, `og:description`, `og:image`, `og:url`, `og:type`
- [ ] Twitter Card tags: `twitter:card = summary_large_image`, `twitter:title`, `twitter:description`, `twitter:image`
- [ ] Blog posts: `article:published_time`, `article:author`
- [ ] Canonical `<link rel="canonical">` on all pages pointing to the preferred URL
- [ ] Verified via `curl` (SSR returns meta tags in HTML head)

---

### US-012.3 — Sitemap Generation
**As a** search engine,
**I want** a complete, up-to-date sitemap,
**So that** I can discover and index all published content promptly.

**Acceptance Criteria:**
- [ ] `GET /sitemap.xml` endpoint on the ASP.NET API generates sitemap dynamically
- [ ] Sitemap includes: Home, `/learn`, all active topic pages, all published lesson pages, `/blog`, all published blog post pages, `/tools`, all active tool pages, `/pricing`, `/about`, `/contact`
- [ ] `<lastmod>` set to content's `UpdatedAt` or `PublishedAt` date
- [ ] `<priority>` values: Homepage 1.0, Topics 0.9, Lessons 0.8, Blog posts 0.8, Other 0.6
- [ ] `<changefreq>`: Lessons "weekly", Blog posts "weekly", Homepage "daily"
- [ ] Sitemap regenerated on each API request (or cached for 1 hour in Redis)
- [ ] Sitemap URL submitted in `robots.txt`
- [ ] Sitemap stays under 50,000 URLs and 50MB (split into sitemap index files if needed at scale)

---

### US-012.4 — robots.txt
**As a** search engine crawler,
**I want** a properly configured `robots.txt`,
**So that** I crawl public content and ignore internal/private routes.

**Acceptance Criteria:**
- [ ] `robots.txt` served at `https://[domain]/robots.txt`
- [ ] Allow crawling: `/`, `/learn/`, `/blog/`, `/tools/`, `/pricing`, `/about`, `/contact`
- [ ] Disallow: `/admin/`, `/profile/`, `/login`, `/register`, `/api/`
- [ ] `Sitemap:` directive points to sitemap URL
- [ ] `robots.txt` is static (not dynamically generated)

---

### US-012.5 — Redis Caching Strategy
**As a** developer,
**I want** frequently accessed data cached in Redis,
**So that** the most popular pages are served in milliseconds without hitting the database on every request.

**Acceptance Criteria:**
- [ ] Topics list (`GET /api/topics`): cached for 10 minutes; cache key `topics:{language}`
- [ ] Individual topic with lessons (`GET /api/topics/:slug/lessons`): cached for 10 minutes; key `topic:{slug}:{language}`
- [ ] Individual lesson (`GET /api/lessons/:slug`): cached for 30 minutes; key `lesson:{slug}`
- [ ] Blog post list (`GET /api/blog`): cached for 5 minutes; key `blog:list:{page}:{category}:{language}`
- [ ] Individual blog post (`GET /api/blog/:slug`): cached for 30 minutes; key `blog:{slug}`
- [ ] Cache invalidation: when Admin publishes/updates a topic, lesson, or post — corresponding Redis keys deleted
- [ ] User-specific data (progress, read history) is NEVER cached server-side — always DB
- [ ] Cache miss rate monitored (log on cache miss in dev for tuning visibility)

---

### US-012.6 — Image Optimization
**As a** user on a slow connection,
**I want** images to load quickly and not shift the page layout,
**So that** my reading experience is smooth even on a 4G connection.

**Acceptance Criteria:**
- [ ] All `<img>` tags have explicit `width` and `height` attributes (prevents layout shift — CLS)
- [ ] `loading="lazy"` on all images below the fold
- [ ] Featured images for blog posts and topics uploaded in WebP format (or converted server-side)
- [ ] Azure Blob Storage CDN serves images (not the API server)
- [ ] Images have descriptive `alt` text (required for both SEO and accessibility)
- [ ] Hero images (above fold): `loading="eager"` + `<link rel="preload">` in SSR HTML head
- [ ] Max image width: 1200px — no serving 4000px images that display at 600px
- [ ] Lighthouse Performance score >= 85 on mobile (lesson and blog detail pages)

---

### US-012.7 — Angular Lazy Loading & Bundle Optimization
**As a** user on first visit,
**I want** the page to load and become interactive quickly,
**So that** I don't bounce before seeing any content.

**Acceptance Criteria:**
- [ ] All feature modules use lazy loading via `loadChildren` in `AppRoutingModule`
- [ ] Admin module: lazy loaded — not included in the initial bundle (admin users are a small %)
- [ ] Initial bundle size: < 250KB gzipped (baseline before content modules)
- [ ] `ng build --configuration production` output analyzed (`source-map-explorer` or `webpack-bundle-analyzer`)
- [ ] `OnPush` change detection strategy used in all list/card components
- [ ] `trackBy` used in all `*ngFor` directives on list components
- [ ] Lighthouse TBT (Total Blocking Time): < 300ms
- [ ] Lighthouse LCP (Largest Contentful Paint): < 2.5 seconds on desktop

---

### US-012.8 — HTTP Caching Headers
**As a** returning user,
**I want** static assets to be served from cache on repeat visits,
**So that** the platform loads instantly after my first visit.

**Acceptance Criteria:**
- [ ] Angular static assets (JS, CSS bundles): `Cache-Control: public, max-age=31536000, immutable` (long cache — filenames include content hash)
- [ ] `index.html` and `sitemap.xml`: `Cache-Control: no-cache` (must revalidate on every request)
- [ ] API responses for public content: `Cache-Control: public, max-age=300, s-maxage=600`
- [ ] API responses for user-specific content: `Cache-Control: private, no-store`
- [ ] Azure Static Web Apps `staticwebapp.config.json` configures correct headers for Angular assets

---

## Dependencies

| Dependency              | Type     | Notes                                                         |
|-------------------------|----------|---------------------------------------------------------------|
| EPIC-001                | Internal | Project scaffold — Angular Universal requires changes at scaffold stage |
| EPIC-003                | Internal | Topic/lesson URLs and content needed for sitemap/meta tags   |
| EPIC-004                | Internal | Blog post URLs and content needed for sitemap/meta tags      |
| Redis                   | Infra    | Caching infrastructure                                        |
| Azure Blob CDN          | Infra    | Image delivery                                                |

---

## Definition of Done

- [ ] All user stories acceptance criteria checked
- [ ] `curl` on a lesson and blog post URL returns full HTML with meta tags (SSR confirmed)
- [ ] `sitemap.xml` accessible and includes all published lessons and blog posts
- [ ] `robots.txt` correctly blocks `/admin/` and allows `/learn/`
- [ ] Redis cache verified: second request for a topic is served from cache (logged as cache hit)
- [ ] Cache invalidation verified: publishing a new lesson removes old topic cache key
- [ ] Lighthouse scores on a production build (lesson page): Performance >= 85, SEO >= 90, Accessibility >= 90
- [ ] Initial Angular bundle < 250KB gzipped (verified with bundle analyzer)
- [ ] Image `alt` text present on all images in a visual audit of the main public pages

---

## Effort Estimate

| Story    | Complexity |
|----------|------------|
| US-012.1 | L          |
| US-012.2 | M          |
| US-012.3 | M          |
| US-012.4 | S          |
| US-012.5 | M          |
| US-012.6 | M          |
| US-012.7 | M          |
| US-012.8 | S          |

**Total Epic Complexity:** Extra Large
**Suggested Sprint Allocation:** 2–3 sprints (integrated across Phase 1 and 2 — not a standalone sprint block)
