# EPIC-010: Contributor Workflow

**Epic ID:** EPIC-010
**Product:** Creolive Digital — Learning Hub
**Created:** 2026-03-22
**Owner:** Product Owner
**Status:** Planned — Phase 3
**Priority:** P3 — Growth Feature

---

## Epic Vision

Content scale requires community. A single admin or editorial team can only produce so much. The Contributor workflow opens the door to a curated community of writers and educators who submit content for Creolive Digital's review and publish it under admin supervision. Contributors are not free agents — every submission is reviewed and approved before going live. This protects quality while dramatically increasing content throughput. Done right, this turns Creolive Digital from a publisher into a platform.

---

## Business Value

- Scales content production without proportional scaling of editorial headcount
- Attracts knowledgeable community members who want to teach and build reputation
- Signals platform maturity and open ecosystem to learners
- Published contributors become advocates who share their content — organic distribution
- Contributor-to-Editor promotion pathway incentivizes quality over quantity

---

## Scope

### In Scope
- Contributor request / application form (how a user becomes a Contributor)
- Admin approval of contributor applications
- Contributor content submission (blog posts — Phase 3; lessons — future consideration)
- Submission review workflow: Draft → Submitted → Approved/Rejected
- Admin feedback on rejected submissions (rejection reason)
- Contributor dashboard: submission history and status
- Editor promotion: Admin can promote a Contributor to Editor role

### Out of Scope
- Open guest contributions (no account required — manual request only per PRD)
- Contributor compensation / royalty tracking (future phase)
- Lesson submissions by contributors (blog posts only in Phase 3)
- Public contributor profiles (future phase)

---

## User Stories

### US-010.1 — Apply to Become a Contributor
**As a** registered user who wants to contribute content,
**I want** to apply to become a Contributor,
**So that** I can submit articles to Creolive Digital for review and potential publication.

**Acceptance Criteria:**
- [ ] "Become a Contributor" link accessible from user profile and footer
- [ ] Page URL: `/contribute`
- [ ] Application form fields: Full Name (pre-filled), Email (pre-filled, read-only), Areas of Expertise (multi-select: AI Tools, Certification Prep, etc.), Writing Sample (textarea — minimum 200 chars), Motivation ("Why do you want to contribute?"), Portfolio URL (optional)
- [ ] Application creates a `ContributorRequest` record with `Status = Pending`
- [ ] Success message: "Your application has been submitted. We'll review it within 5 business days."
- [ ] Users who are already Contributors or above see "You're already a contributor" message instead of form
- [ ] Users with a pending application see "Your application is under review" with submitted date
- [ ] API: `POST /api/contributor-requests` — requires auth (RegisteredUser role minimum)

---

### US-010.2 — Admin Reviews Contributor Applications
**As an** admin,
**I want** to review, approve, or reject contributor applications,
**So that** I can curate a quality contributor pool without letting the platform become a free-for-all.

**Acceptance Criteria:**
- [ ] Route: `/admin/contributor-requests`
- [ ] Table: Applicant Name, Email, Expertise Areas, Applied Date, Status, Actions
- [ ] Filter by: Status (Pending / Approved / Rejected)
- [ ] "View Application" opens a modal with full application details
- [ ] Approve: changes user role to `Contributor`; application `Status = Approved`; email sent to user
- [ ] Reject: rejection reason field (required, free text); application `Status = Rejected`; email sent to user with reason
- [ ] Approved users immediately gain access to contributor content submission tools
- [ ] API: `GET /api/admin/contributor-requests`, `PUT /api/admin/contributor-requests/:id/approve`, `PUT /api/admin/contributor-requests/:id/reject`

---

### US-010.3 — Contributor Submits a Blog Post
**As a** contributor,
**I want** to write and submit a blog post for editorial review,
**So that** my content can reach Creolive Digital's audience.

**Acceptance Criteria:**
- [ ] Contributor can access a limited version of the content creation form at `/admin/blogs/new`
- [ ] Contributor form: Title, Featured Image, Category, Tags, Language, Content (rich text editor)
- [ ] Contributor does NOT see: Status (Draft/Published/Review) as a manual toggle — only "Save Draft" and "Submit for Review"
- [ ] "Submit for Review" changes post `Status = Review`; admin notified (badge count on admin sidebar)
- [ ] Contributor can save drafts and return to edit before submitting
- [ ] Contributor can see their own submissions only — cannot browse other contributors' posts
- [ ] Contributor cannot delete a post that has been submitted for review (only admin can delete)
- [ ] API: `POST /api/admin/blog` (Contributor role allowed, but `Status` forced to `Review` on submit)

---

### US-010.4 — Admin Reviews and Publishes Contributor Submissions
**As an** admin or editor,
**I want** to review submitted blog posts and publish or return them with feedback,
**So that** quality is maintained and contributors receive useful guidance.

**Acceptance Criteria:**
- [ ] In admin blog list, "Review" status posts are highlighted and appear in a "Pending Review" filter
- [ ] "Review" action opens the blog post in edit mode with additional reviewer actions
- [ ] Publish: changes `Status = Published`, sets `PublishedAt = now`, `AuthorId` = contributor's user ID; email sent to contributor "Your post has been published!"
- [ ] Return with feedback: `Status = Draft`, reviewer feedback text sent to contributor via email; contributor can edit and resubmit
- [ ] Reject: `Status = Rejected`, reason required, contributor notified; post archived (not visible to contributor or public)
- [ ] Admin/Editor can edit the content before publishing (minor copy edits)
- [ ] Published contributor posts display contributor's name as author

---

### US-010.5 — Contributor Dashboard
**As a** contributor,
**I want** to see the status of all my submissions,
**So that** I know what's been published, what's under review, and what needs revision.

**Acceptance Criteria:**
- [ ] `/profile/contributions` tab added to the user profile sidebar navigation (visible to Contributors only)
- [ ] Table: Post Title, Category, Submitted Date, Status (Draft / Under Review / Published / Returned / Rejected), Actions
- [ ] Draft: "Edit" and "Submit for Review" actions
- [ ] Under Review: read-only; "In review" status indicator
- [ ] Published: "View Post" link to the public blog post
- [ ] Returned: "Edit" action + reviewer feedback shown as an alert at the top of the edit form
- [ ] Rejected: "Rejected" badge, rejection reason shown; no resubmit option (must start a new post)
- [ ] "Write New Post" button always visible

---

### US-010.6 — Promote Contributor to Editor
**As an** admin,
**I want** to promote a trusted contributor to editor role,
**So that** prolific contributors can publish directly without requiring review for every post.

**Acceptance Criteria:**
- [ ] In `/admin/users`, role dropdown includes `Editor` as an option when viewing a `Contributor`
- [ ] Promotion sends an email to the user: "Congratulations — you've been promoted to Editor at Creolive Digital"
- [ ] Editor role grants: direct publish rights, no review step required, access to all admin content sections except user management
- [ ] Demotion (Editor → Contributor) also possible through same role dropdown
- [ ] Admin cannot demote another Admin (role protection for Admin accounts)

---

## Dependencies

| Dependency              | Type     | Notes                                                     |
|-------------------------|----------|-----------------------------------------------------------|
| EPIC-001                | Internal | Scaffold, design tokens                                   |
| EPIC-002                | Internal | Auth and role management system                           |
| EPIC-004                | Internal | Blog post data model and API                              |
| EPIC-008                | Internal | Admin panel blog management screens (extended in this epic)|
| EPIC-007                | Internal | User profile navigation (contributor tab added)           |
| Email service           | External | Application approval/rejection, submission status emails  |

---

## Definition of Done

- [ ] All user stories acceptance criteria checked
- [ ] Full contributor journey tested: Register → Apply → Admin approves → Contributor submits post → Admin publishes → Post visible on public blog
- [ ] Rejected application: contributor receives email with reason; cannot reapply immediately (cooldown period? — define with product)
- [ ] Contributor cannot see other contributors' posts in admin
- [ ] "Return with feedback" flow: contributor receives feedback, edits post, resubmits
- [ ] Editor promotion: contributor gains direct publish rights immediately
- [ ] Contributor dashboard shows correct status for each submission state

---

## Effort Estimate

| Story    | Complexity |
|----------|------------|
| US-010.1 | S          |
| US-010.2 | M          |
| US-010.3 | M          |
| US-010.4 | M          |
| US-010.5 | M          |
| US-010.6 | S          |

**Total Epic Complexity:** Large
**Suggested Sprint Allocation:** 2 sprints (Phase 3)
