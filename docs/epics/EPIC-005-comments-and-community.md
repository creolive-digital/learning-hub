# EPIC-005: Comments & Community Engagement

**Epic ID:** EPIC-005
**Product:** Creolive Digital — Learning Hub
**Created:** 2026-03-22
**Owner:** Product Owner
**Status:** Ready for Sprint Planning
**Priority:** P2 — High Value, Post-Core

---

## Epic Vision

Learning in isolation is less effective than learning in community. Comments transform static content into conversations — a reader asks a question, another answers it, the author clarifies a point. This epic delivers a focused comment system for blog posts and lessons that drives engagement, signals content quality, and gives the admin team moderation control. Comments are not anonymous. They are not a forum. They are focused, contextual exchanges that add value to the content they accompany.

---

## Business Value

- Increases time-on-site as users read and write comments
- Creates a reason to register: "Join the conversation" — drives free registration conversions
- User-generated Q&A under lessons reduces repetitive support questions
- Comment moderation protects brand reputation from spam and abuse
- Comment activity signals which content is engaging — informs future content planning

---

## Scope

### In Scope
- Comment submission on blog posts (registered users only)
- Comment submission on lessons (registered users only)
- Comment display: threaded (1 level deep — reply to a comment, not reply-to-reply)
- Admin comment moderation: approve, delete
- Auto-approval setting (configurable per content type)
- Comment count display on blog post cards and lesson pages
- Basic spam protection (rate limiting, profanity filter hook)

### Out of Scope
- Nested threading beyond 1 level
- Comment voting / likes
- @mention notifications
- Email notifications for comment replies (future phase)
- Guest (unauthenticated) comments
- Admin comments module UI (EPIC-008 covers the admin panel side)

---

## User Stories

### US-005.1 — View Comments on Blog Post
**As a** visitor or registered user,
**I want** to read comments other users have left on a blog post,
**So that** I can see different perspectives and questions before deciding to add my own.

**Acceptance Criteria:**
- [ ] Comment section appears below blog post content, separated by a divider
- [ ] Section header: "Comments (X)" where X is the approved comment count
- [ ] Each comment displays: author avatar (initials fallback, `--radius-full`), author name, timestamp (relative: "2 hours ago"), comment text
- [ ] Comments sorted by created date, oldest first
- [ ] "Load more" pagination — 10 comments loaded initially, "Load more" fetches next 10
- [ ] Replies to comments displayed indented under parent comment (1 level only)
- [ ] Empty state: "Be the first to comment" with registration prompt for guests
- [ ] Guest visitors see comments but cannot submit — "Log in to comment" prompt shown
- [ ] API: `GET /api/comments?blogPostId=:id&page=&pageSize=` — only approved comments returned

---

### US-005.2 — Submit a Comment on Blog Post
**As a** registered user,
**I want** to leave a comment on a blog post,
**So that** I can share my thoughts, ask questions, or help other readers.

**Acceptance Criteria:**
- [ ] Comment form appears above the comment list for authenticated users
- [ ] Textarea: min 10 chars, max 1000 chars; character counter shown
- [ ] "Submit Comment" button — Primary Blue variant
- [ ] On submit: spinner shown; form disabled until response received
- [ ] If auto-approval is ON: comment appears immediately in the list
- [ ] If auto-approval is OFF: success message "Your comment is awaiting moderation"
- [ ] Empty or too-short comment shows inline validation error
- [ ] Rate limiting: max 3 comments per user per minute — `429` response shown as alert
- [ ] API: `POST /api/comments` (body: `{ content, blogPostId }`) — requires JWT

---

### US-005.3 — Reply to a Comment
**As a** registered user,
**I want** to reply directly to another user's comment,
**So that** responses stay contextually linked and conversations are easy to follow.

**Acceptance Criteria:**
- [ ] "Reply" link appears below each comment
- [ ] Clicking "Reply" opens an inline textarea below the target comment
- [ ] Reply form identical to main comment form (10–1000 chars, submit button)
- [ ] Submitted reply appears indented under the parent comment
- [ ] Maximum nesting: 1 level — "Reply" link is hidden on replies (no reply-to-reply)
- [ ] API: `POST /api/comments` (body: `{ content, blogPostId, parentCommentId }`)

---

### US-005.4 — Comments on Lessons
**As a** learner,
**I want** to ask questions or share notes on a lesson page,
**So that** the community can help clarify concepts I find confusing.

**Acceptance Criteria:**
- [ ] Comment section appears at the bottom of lesson detail pages (identical UX to blog post comments)
- [ ] Comment count shown in lesson page sidebar
- [ ] API calls use `lessonId` instead of `blogPostId` — same `Comment` entity, different FK
- [ ] Premium lesson comments: only premium users can comment on premium lessons
- [ ] Free lesson comments: all registered users can comment
- [ ] API: `GET /api/comments?lessonId=:id`, `POST /api/comments` (body: `{ content, lessonId }`)

---

### US-005.5 — Comment Moderation (Admin)
**As an** admin,
**I want** to review, approve, and delete comments,
**So that** the community space remains respectful and on-topic.

**Acceptance Criteria:**
- [ ] Admin can view all pending (unapproved) comments in the admin panel
- [ ] Admin can view all approved comments with filter by: content type (blog/lesson), date, author
- [ ] Approve action: sets `IsApproved = true`, comment becomes visible to public
- [ ] Delete action: hard deletes the comment record; confirmation dialog required
- [ ] Bulk actions: select multiple → bulk approve or bulk delete
- [ ] Comment moderation does not require a page reload (optimistic UI update)
- [ ] Admin can configure auto-approval ON/OFF per content type (blog vs lesson) from a settings panel
- [ ] API: `GET /api/admin/comments`, `PUT /api/admin/comments/:id/approve`, `DELETE /api/admin/comments/:id` — Admin role required

---

### US-005.6 — Comment Count Display
**As a** reader browsing the blog listing,
**I want** to see how many comments a post has,
**So that** I can identify which posts have active discussions.

**Acceptance Criteria:**
- [ ] Comment count displayed on blog post cards on the listing page
- [ ] Comment icon (speech bubble, Material Icons) + count number
- [ ] Count reflects only approved comments
- [ ] Zero comments: icon shown with "0" or icon only — no hiding
- [ ] Count updates correctly after a user submits an approved comment
- [ ] API: `blogPostsCount` included in `BlogPostDto` response

---

### US-005.7 — Spam & Abuse Protection
**As an** admin,
**I want** basic protections against comment spam,
**So that** the moderation queue doesn't become unmanageable.

**Acceptance Criteria:**
- [ ] Rate limiting: max 3 comment submissions per user per 60 seconds (API-enforced)
- [ ] Minimum comment length 10 characters enforced at API level (not just UI)
- [ ] Maximum comment length 1000 characters enforced at API level
- [ ] Comment content HTML-stripped server-side before storage (no HTML tags in comments)
- [ ] Users who have had 3+ comments deleted can be flagged as "restricted" by admin
- [ ] Restricted users' comments always go to moderation queue regardless of auto-approval setting

---

## Dependencies

| Dependency              | Type     | Notes                                             |
|-------------------------|----------|---------------------------------------------------|
| EPIC-001                | Internal | Shared components (alert, avatar, form inputs)    |
| EPIC-002                | Internal | Auth required — comments are registered-user only |
| EPIC-003                | Internal | Lesson detail page must exist                     |
| EPIC-004                | Internal | Blog post detail page must exist                  |
| EPIC-008                | Internal | Admin moderation UI panel                         |

---

## Definition of Done

- [ ] All user stories acceptance criteria checked
- [ ] Comment submission → display flow tested end-to-end (with auto-approval ON)
- [ ] Moderation flow tested: submit → pending → admin approves → visible on page
- [ ] Reply nesting works correctly; reply-to-reply is blocked
- [ ] Rate limiting tested: 4th comment within 60 seconds returns `429`
- [ ] HTML injection in comment body is stripped server-side
- [ ] Premium lesson comment gating tested: free user blocked
- [ ] Admin delete with confirmation dialog tested
- [ ] Comment count on blog listing updates correctly
- [ ] Mobile: comment form and list usable on 375px width

---

## Effort Estimate

| Story    | Complexity |
|----------|------------|
| US-005.1 | M          |
| US-005.2 | M          |
| US-005.3 | S          |
| US-005.4 | S          |
| US-005.5 | M          |
| US-005.6 | S          |
| US-005.7 | S          |

**Total Epic Complexity:** Medium
**Suggested Sprint Allocation:** 1–2 sprints
