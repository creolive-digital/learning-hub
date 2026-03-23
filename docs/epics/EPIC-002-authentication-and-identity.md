# EPIC-002: Authentication & Identity Management

**Epic ID:** EPIC-002
**Product:** Creolive Digital — Learning Hub
**Created:** 2026-03-22
**Owner:** Product Owner
**Status:** Ready for Sprint Planning
**Priority:** P0 — Critical Path (Required before any personalized features)

---

## Epic Vision

Every user interaction on Creolive Digital is shaped by who the user is — a guest browsing freely, a registered learner tracking progress, or an admin managing content. This epic establishes the identity layer: registration, login, JWT-based sessions, role enforcement, and password recovery. Get this wrong and the entire platform's security and user trust collapses. Get it right and every subsequent epic builds on a dependable foundation.

---

## Business Value

- Enables the freemium model — only authenticated users access premium features
- Protects admin and contributor functionality behind role-based gates
- Builds user trust through secure, standard authentication patterns
- Enables progress tracking, personalized content, and comment attribution (delivered in later epics)
- Password reset reduces support burden from locked-out users

---

## Scope

### In Scope
- User registration (email + password)
- Email verification on registration
- Login with JWT access token + refresh token
- Role-based authorization: Admin, Editor, Contributor, RegisteredUser, PremiumUser, Guest
- Password reset via email
- Token refresh flow
- Logout (token invalidation)
- Angular auth guards (`AuthGuard`, `AdminGuard`)
- JWT interceptor (auto-attach token to API requests)
- Protected route redirect logic

### Out of Scope
- Social login (OAuth — Phase 4 per PRD)
- Subscription/payment-gated access (EPIC-009)
- Admin user management UI (EPIC-008)
- Contributor request workflow (EPIC-010)

---

## User Stories

### US-002.1 — User Registration
**As a** visitor,
**I want** to create an account with my email and password,
**So that** I can access personalized features like progress tracking and comments.

**Acceptance Criteria:**
- [ ] Registration form: Full Name, Email, Password, Confirm Password
- [ ] Password rules enforced: min 8 chars, at least one uppercase, one number, one special character
- [ ] Email uniqueness validated — clear error if already registered
- [ ] On success: verification email sent; user shown "Check your email" message
- [ ] Account created with role `RegisteredUser` by default
- [ ] Password stored as bcrypt hash via ASP.NET Identity — plaintext never stored
- [ ] CSRF protection on the form
- [ ] Input fields use design-system error states on validation failure
- [ ] API: `POST /api/auth/register` returns `201 Created` or `400 Bad Request` with field-level errors

---

### US-002.2 — Email Verification
**As a** newly registered user,
**I want** to verify my email address by clicking a link,
**So that** my account is confirmed as legitimate and activated.

**Acceptance Criteria:**
- [ ] Verification email sent immediately on registration
- [ ] Email contains a time-limited token link (expires 24 hours)
- [ ] Clicking link activates account and redirects to login with success message
- [ ] Unverified users can log in but see a persistent banner prompting verification
- [ ] Resend verification email option available from the banner
- [ ] API: `GET /api/auth/verify-email?token=xxx` returns `200 OK` or `400 Bad Request`

---

### US-002.3 — User Login
**As a** registered user,
**I want** to log in with my email and password,
**So that** I can access my personalized dashboard and protected content.

**Acceptance Criteria:**
- [ ] Login form: Email, Password, "Remember me" checkbox
- [ ] On success: access token (15 min expiry) + refresh token (7 days) returned
- [ ] Tokens stored: access token in memory; refresh token in `httpOnly` cookie
- [ ] "Remember me" checked: refresh token expiry extends to 30 days
- [ ] Failed login: generic error ("Invalid email or password") — do not reveal which is wrong
- [ ] Account lockout after 5 consecutive failed attempts (30-minute lockout)
- [ ] Redirect to originally requested URL after login (if redirected from a guard)
- [ ] API: `POST /api/auth/login` returns `{ accessToken, user: { id, name, role } }` or `401`

---

### US-002.4 — Token Refresh
**As a** logged-in user,
**I want** my session to automatically renew without asking me to log in again,
**So that** I am not disruptively signed out in the middle of using the platform.

**Acceptance Criteria:**
- [ ] Angular `AuthInterceptor` detects `401` responses and attempts token refresh
- [ ] `POST /api/auth/refresh-token` uses `httpOnly` cookie to issue new access token
- [ ] Failed refresh (expired/invalid cookie) redirects user to login
- [ ] All in-flight requests are queued and retried after successful refresh (no duplicate calls lost)
- [ ] Refresh token is rotated on each use (old token invalidated)

---

### US-002.5 — Logout
**As a** logged-in user,
**I want** to log out securely,
**So that** my session is fully terminated and no one else on this device can access my account.

**Acceptance Criteria:**
- [ ] Logout clears access token from memory
- [ ] `POST /api/auth/logout` invalidates the refresh token server-side
- [ ] `httpOnly` cookie cleared on logout
- [ ] User redirected to home page after logout
- [ ] Back button after logout does not restore authenticated state

---

### US-002.6 — Password Reset
**As a** user who has forgotten their password,
**I want** to reset it via a link sent to my email,
**So that** I can regain access to my account without contacting support.

**Acceptance Criteria:**
- [ ] "Forgot Password" link on login page
- [ ] Password reset request form: Email field only
- [ ] Always shows "If this email is registered, you'll receive a reset link" — no user enumeration
- [ ] Reset email contains time-limited link (expires 1 hour)
- [ ] Reset form: New Password + Confirm Password with same rules as registration
- [ ] On success: user redirected to login with success toast
- [ ] Used token cannot be reused
- [ ] API: `POST /api/auth/forgot-password`, `POST /api/auth/reset-password`

---

### US-002.7 — Role-Based Authorization (Angular Guards)
**As a** security architect,
**I want** Angular route guards that enforce role-based access,
**So that** unauthorized users cannot reach protected pages even by typing URLs directly.

**Acceptance Criteria:**
- [ ] `AuthGuard` — blocks unauthenticated users; redirects to `/login` with `returnUrl`
- [ ] `AdminGuard` — blocks non-Admin users; redirects to home with "Access Denied" toast
- [ ] `PremiumGuard` — blocks non-Premium users on premium lesson routes; redirects to `/pricing`
- [ ] Guards use `AuthService.currentUser$` observable — reactive, not local storage reads
- [ ] All `/admin/**` routes protected by `AdminGuard`
- [ ] All `/profile/**` routes protected by `AuthGuard`
- [ ] Premium lesson routes protected by `PremiumGuard`

---

### US-002.8 — Role-Based Authorization (API)
**As a** backend developer,
**I want** API endpoints protected with role-based authorization attributes,
**So that** even a direct API call from Postman cannot bypass role checks.

**Acceptance Criteria:**
- [ ] `[Authorize]` on all non-public endpoints
- [ ] `[Authorize(Roles = "Admin")]` on all `/api/admin/**` endpoints
- [ ] `[Authorize(Roles = "Admin,Editor")]` on content creation endpoints
- [ ] `[AllowAnonymous]` explicitly declared on public endpoints (topics, blog list, tools list)
- [ ] `403 Forbidden` returned (not `401`) when authenticated user lacks required role
- [ ] JWT validation: issuer, audience, expiry, signature all checked

---

### US-002.9 — Auth UI Design Implementation
**As a** user,
**I want** the login and registration pages to look professional and on-brand,
**So that** my first impression of Creolive Digital is one of quality and trust.

**Acceptance Criteria:**
- [ ] Login page: centered card layout, brand logo at top, Primary Blue button
- [ ] Register page: same layout, multi-field form with inline validation
- [ ] "Forgot Password" page: minimal, email-only form
- [ ] "Reset Password" page: new password + confirm password
- [ ] All pages fully responsive (mobile-first)
- [ ] All form states (default, focus, error, success) use design-system.md tokens
- [ ] Loading spinner on submit buttons during API calls
- [ ] Error alerts use `AlertComponent` danger variant

---

## Dependencies

| Dependency              | Type     | Notes                                          |
|-------------------------|----------|------------------------------------------------|
| EPIC-001                | Internal | Shared components, SCSS tokens, Angular scaffold, API scaffold must be complete |
| Email service           | External | SMTP provider (SendGrid or similar) needed for verification and reset emails |
| ASP.NET Identity        | Framework | Built into .NET 8 — no third-party auth server needed for Phase 1 |

---

## Definition of Done

- [ ] All user stories acceptance criteria checked
- [ ] Full auth flow tested end-to-end: Register → Verify → Login → Refresh → Logout
- [ ] Password reset flow tested end-to-end
- [ ] All role guard scenarios tested (unit tests for guards + integration tests for API authorization)
- [ ] No plaintext passwords, tokens, or secrets in logs or responses
- [ ] Account lockout tested (5 failed attempts)
- [ ] Token refresh tested (access token expired, refresh succeeds, in-flight requests retried)
- [ ] Mobile responsive check on all auth pages
- [ ] Security review: no user enumeration on forgot-password; no token reuse; httpOnly cookie confirmed

---

## Effort Estimate

| Story    | Complexity |
|----------|------------|
| US-002.1 | M          |
| US-002.2 | M          |
| US-002.3 | M          |
| US-002.4 | M          |
| US-002.5 | S          |
| US-002.6 | M          |
| US-002.7 | S          |
| US-002.8 | S          |
| US-002.9 | M          |

**Total Epic Complexity:** Large
**Suggested Sprint Allocation:** 2 sprints
