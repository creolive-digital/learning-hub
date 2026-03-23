# EPIC-007: User Profile & Dashboard

**Epic ID:** EPIC-007
**Product:** Creolive Digital — Learning Hub
**Created:** 2026-03-22
**Owner:** Product Owner
**Status:** Ready for Sprint Planning
**Priority:** P2 — High Value, Post-Core

---

## Epic Vision

A learner who can see their own progress is a learner who keeps coming back. The User Dashboard is the personal HQ for every registered user — a clear view of what they've learned, what they've read, and what their subscription status is. It answers the questions every active learner has: "Where did I leave off?", "How much of this topic have I covered?", "Is my subscription still active?". This epic transforms passive content consumers into engaged, returning learners.

---

## Business Value

- Progress visibility is the primary driver of learning habit formation
- Dashboard exposes subscription status — natural trigger for upgrade decisions
- "Continue where you left off" dramatically reduces re-entry friction
- Read/unread blog summary gives users a personalized content digest
- Strong user dashboard reduces churn: users who see measurable progress don't abandon the platform

---

## Scope

### In Scope
- User profile page (name, email, change password)
- Learning dashboard: topic progress summary, recently accessed lessons
- Blog reading history: posts read, unread posts
- Subscription status display (plan, expiry, upgrade CTA if on free tier)
- Avatar / initials display (no photo upload in Phase 1)

### Out of Scope
- Bookmarks / saved content (future phase)
- Notification preferences (future phase)
- Detailed activity timeline
- Social features (public profile, followers)
- Profile photo upload (Phase 2)
- Subscription management / cancellation UI (EPIC-009)

---

## User Stories

### US-007.1 — Dashboard Overview Page
**As a** registered user,
**I want** a personal dashboard that summarizes my learning activity at a glance,
**So that** I know exactly where I stand and what to do next without hunting through the platform.

**Acceptance Criteria:**
- [ ] Page URL: `/profile` (redirect from `/profile/dashboard`)
- [ ] Protected by `AuthGuard` — redirect to `/login` for unauthenticated users
- [ ] Greeting: "Welcome back, [First Name]" with current date
- [ ] Summary cards (use Admin Data Card variant from design-system.md):
  - Topics In Progress (count)
  - Lessons Completed (total across all topics)
  - Blog Posts Read (total)
  - Subscription Status (Free / Premium — with expiry date if Premium)
- [ ] "Continue Learning" section: last 3 accessed lessons with "Resume" button
- [ ] "Topics In Progress" section: topics with < 100% completion, sorted by last accessed
- [ ] Responsive: 2-up stats on mobile, 4-up on desktop

---

### US-007.2 — Learning Progress Detail
**As a** registered user,
**I want** to see my detailed progress for each topic I've started,
**So that** I can plan which topics to focus on and feel motivated by visible completion.

**Acceptance Criteria:**
- [ ] Page URL: `/profile/progress`
- [ ] Lists all topics the user has started (at least 1 lesson completed)
- [ ] For each topic: topic name, icon, progress bar (`--lime-500`, design-system.md section 8.6), "X of Y lessons completed", last accessed date
- [ ] Progress bar fills proportionally (e.g., 3 of 10 = 30% wide)
- [ ] "Resume" button links to the next incomplete lesson for that topic
- [ ] "Completed" badge (lime, `--lime-500`) shown on 100% complete topics
- [ ] Topics sorted: in-progress first (by last accessed), completed at bottom
- [ ] Empty state: "You haven't started any topics yet" + link to `/learn`
- [ ] API: `GET /api/user/progress` returns all `UserProgress` records for authenticated user

---

### US-007.3 — Blog Reading History
**As a** registered user,
**I want** to see which blog posts I've already read,
**So that** I can focus my reading time on new content rather than accidentally re-reading old posts.

**Acceptance Criteria:**
- [ ] Page URL: `/profile/reading-history`
- [ ] Lists all blog posts the user has read, sorted by `ReadAt` date descending
- [ ] Each item shows: post title (clickable link to post), category, read date ("Read on March 15, 2026")
- [ ] Unread count summary at the top: "You have X unread posts"
- [ ] "Browse New Posts" button links to `/blog` (filtered to show unread first)
- [ ] Empty state: "You haven't read any blog posts yet" + link to `/blog`
- [ ] Pagination: 20 items per page
- [ ] API: `GET /api/user/blog-reads` returns all `UserBlogRead` records for authenticated user

---

### US-007.4 — User Profile Settings
**As a** registered user,
**I want** to view and update my profile information,
**So that** my account reflects my correct name and I can maintain my own security.

**Acceptance Criteria:**
- [ ] Page URL: `/profile/settings`
- [ ] Display: Full Name (editable), Email (read-only — cannot be changed in Phase 1), Member since date
- [ ] Avatar: circle with initials from Full Name, `--blue-100` background, `--blue-700` text
- [ ] "Update Name" form: name field + "Save Changes" button (Primary Blue)
- [ ] On save success: success toast "Profile updated"
- [ ] "Change Password" form: Current Password, New Password, Confirm New Password
- [ ] New password rules same as registration
- [ ] On password change success: user is NOT logged out — success toast only
- [ ] All form validation uses design-system error states
- [ ] API: `PUT /api/user/profile` (name update); `PUT /api/user/change-password`

---

### US-007.5 — Subscription Status Display
**As a** registered user,
**I want** to see my current subscription status on my dashboard,
**So that** I know whether I'm on a free or premium plan and when my subscription expires.

**Acceptance Criteria:**
- [ ] Subscription status card on dashboard overview
- [ ] Free tier: shows "Free Plan", list of what they're missing (premium lessons), "Upgrade to Premium" button (`--red-500` Accent)
- [ ] Premium tier: shows "Premium Plan", expiry date ("Active until June 30, 2026"), "Manage Subscription" link
- [ ] Expired premium: shows "Your Premium subscription has expired" with Upgrade CTA
- [ ] "Upgrade to Premium" navigates to `/pricing`
- [ ] API: subscription status embedded in `/api/user/profile` response

---

### US-007.6 — Profile Navigation
**As a** registered user,
**I want** a clear navigation structure within my profile section,
**So that** I can move between dashboard, progress, reading history, and settings without confusion.

**Acceptance Criteria:**
- [ ] Left sidebar (desktop) or tab bar (mobile) with links to:
  - Dashboard (overview)
  - My Progress
  - Reading History
  - Settings
- [ ] Active nav item styled with `--blue-500` left border and `--blue-50` background
- [ ] User avatar and name shown at the top of the sidebar
- [ ] Mobile: collapsible tab navigation below the page header

---

## Dependencies

| Dependency              | Type     | Notes                                                         |
|-------------------------|----------|---------------------------------------------------------------|
| EPIC-001                | Internal | Scaffold, design tokens, shared components                    |
| EPIC-002                | Internal | Auth required — entire epic is authenticated-only             |
| EPIC-003                | Internal | Progress data generated by lesson reads                       |
| EPIC-004                | Internal | Reading history data generated by blog reads                  |
| EPIC-009                | Internal | Subscription status (display only in this epic — management in EPIC-009) |

---

## Definition of Done

- [ ] All user stories acceptance criteria checked
- [ ] Dashboard loads with correct counts (progress, reads, subscription)
- [ ] "Continue Learning" links to the correct next incomplete lesson
- [ ] Progress bar math verified: correct percentage shown for each topic
- [ ] Subscription status displays correctly for Free, Premium (active), and Premium (expired) states
- [ ] Password change tested: old password required; new password validated
- [ ] All profile pages redirect unauthenticated users to `/login`
- [ ] Mobile: sidebar collapses to tab navigation at `sm` breakpoint
- [ ] Empty states shown correctly on first login (no progress, no reading history)

---

## Effort Estimate

| Story    | Complexity |
|----------|------------|
| US-007.1 | M          |
| US-007.2 | M          |
| US-007.3 | S          |
| US-007.4 | M          |
| US-007.5 | S          |
| US-007.6 | S          |

**Total Epic Complexity:** Medium
**Suggested Sprint Allocation:** 1–2 sprints
