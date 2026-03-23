# EPIC-009: Subscription & Premium Access

**Epic ID:** EPIC-009
**Product:** Creolive Digital — Learning Hub
**Created:** 2026-03-22
**Owner:** Product Owner
**Status:** Planned — Phase 2
**Priority:** P1 — Revenue Critical

---

## Epic Vision

The freemium model only generates revenue when users convert to paid subscriptions. This epic delivers the complete subscription journey: a compelling pricing page, seamless payment checkout, automatic premium access provisioning, and subscription lifecycle management. Done right, this is the moment Creolive Digital becomes a sustainable business. Done wrong, it is a leaky funnel where users bounce at the payment wall. Every friction point in this flow costs money. Every clarity improvement earns it.

---

## Business Value

- Direct revenue generation — the primary monetization mechanism of the platform
- Subscription conversion is the single most important product metric
- Automated access provisioning reduces admin overhead (no manual role changes for each subscriber)
- Subscription status data drives personalization decisions across the entire platform
- Monthly/annual plan options increase average revenue per user (annual plans = lower churn)

---

## Scope

### In Scope
- Pricing page (`/pricing`) with Free vs Premium plan comparison
- Payment checkout flow (Stripe integration — primary; PayHere as alternative for Sri Lanka market)
- Post-payment automatic premium role assignment
- Subscription lifecycle: active, expired, cancelled
- Webhook handling for payment events (payment succeeded, subscription cancelled, payment failed)
- Basic subscription management in user profile (view status, cancel)
- Admin subscription view and manual override
- Monthly and annual billing options

### Out of Scope
- Multiple premium tiers (single "Premium" tier in Phase 1)
- Team / corporate plans (future phase)
- Invoice generation / PDF receipts (future phase — Stripe handles basic receipts)
- Refund processing UI (handled directly in Stripe dashboard in Phase 1)
- Promotional coupon / discount codes (future phase)

---

## User Stories

### US-009.1 — Pricing Page
**As a** visitor or registered user,
**I want** to understand what I get with each plan before I commit to paying,
**So that** I can make an informed decision and not feel misled after subscribing.

**Acceptance Criteria:**
- [ ] Page URL: `/pricing`
- [ ] Two-column comparison: Free vs Premium
- [ ] Free plan column: lists included features (free lessons, blog, tools, comments, progress tracking)
- [ ] Premium plan column: lists all Free features + exclusive premium lesson access
- [ ] Pricing displayed: monthly price (e.g., $X/month) + annual price (e.g., $Y/year, shown with "Save Z%" badge)
- [ ] Annual plan pricing toggle (monthly / annual) — updates displayed price instantly
- [ ] CTA on Free column: "Get Started Free" → `/register`
- [ ] CTA on Premium column: "Subscribe Now" → checkout (or `/login` if not authenticated)
- [ ] Premium column visually highlighted: top border `4px solid --red-500`, subtle `--blue-50` background
- [ ] FAQ section below pricing table (common objections answered)
- [ ] Existing premium users: "Manage Subscription" replaces "Subscribe Now" CTA
- [ ] Existing free registered users: their column highlighted as "Your Current Plan"

---

### US-009.2 — Payment Checkout (Stripe)
**As a** registered user who wants to subscribe,
**I want** to complete my payment securely and quickly,
**So that** I can access premium content immediately after paying.

**Acceptance Criteria:**
- [ ] Checkout initiated by "Subscribe Now" on pricing page
- [ ] Guest users redirected to `/login?returnUrl=/pricing` before checkout
- [ ] Stripe Checkout (hosted Stripe page) used in Phase 1 — no custom card form (reduces PCI scope)
- [ ] Plan selected (monthly or annual) passed to Stripe checkout session creation
- [ ] API: `POST /api/subscriptions/create-checkout-session` (body: `{ planId }`) returns Stripe checkout URL
- [ ] User redirected to Stripe-hosted checkout page
- [ ] On success: Stripe redirects to `/pricing?success=true` — success message shown
- [ ] On cancel: Stripe redirects to `/pricing?cancelled=true` — neutral message shown
- [ ] Premium role assigned only via webhook (not on redirect) — prevents URL manipulation

---

### US-009.3 — Payment Webhook & Premium Provisioning
**As a** system,
**I want** to automatically provision premium access when a payment succeeds,
**So that** users don't wait for a human to grant access.

**Acceptance Criteria:**
- [ ] Webhook endpoint: `POST /api/webhooks/stripe` — receives Stripe events
- [ ] Stripe webhook signature verified before processing any event (reject invalid signatures with `400`)
- [ ] `checkout.session.completed` event:
  - Creates `Subscription` record: `UserId`, `Plan`, `StartDate`, `EndDate`, `Status = Active`
  - Updates user `SubscriptionType = Premium`
  - User `Role` updated to `PremiumUser`
- [ ] `customer.subscription.deleted` event (cancellation):
  - `Subscription.Status = Cancelled`
  - User `SubscriptionType = Free`; `Role = RegisteredUser`
  - Access removed at end of current billing period (not immediately)
- [ ] `invoice.payment_failed` event:
  - `Subscription.Status = PastDue`
  - Email sent to user: "Payment failed — update your payment method"
  - Grace period: 3 days before access suspended
- [ ] All webhook events logged for debugging
- [ ] Webhook endpoint responds `200 OK` within 5 seconds (async processing if needed)

---

### US-009.4 — Subscription Status in User Dashboard
**As a** premium subscriber,
**I want** to see my subscription details in my profile,
**So that** I know when my plan renews, what I'm paying, and how to manage it.

**Acceptance Criteria:**
- [ ] Subscription card on `/profile` dashboard (as defined in US-007.5)
- [ ] Premium active: plan name, billing cycle (Monthly/Annual), renewal date, monthly/annual cost
- [ ] "Manage Subscription" button: opens Stripe Customer Portal (API: `POST /api/subscriptions/portal-session`)
- [ ] Stripe Customer Portal handles: view invoices, update payment method, cancel subscription
- [ ] Past-due status: warning banner "Your payment failed — update your payment method" with link to portal
- [ ] Expired/cancelled: "Your Premium subscription has ended" + "Resubscribe" CTA

---

### US-009.5 — PayHere Integration (Sri Lanka Market)
**As a** Sri Lankan user,
**I want** to pay using a local payment gateway (PayHere),
**So that** I can subscribe without needing an international credit card.

**Acceptance Criteria:**
- [ ] PayHere available as an alternative payment option on pricing page ("Pay with PayHere — Local Cards & Bank Transfer")
- [ ] PayHere checkout initiated via `POST /api/subscriptions/create-payhere-session`
- [ ] PayHere `notify_url` webhook processes payment confirmation server-side
- [ ] On confirmed payment: same provisioning logic as Stripe (Subscription record + Premium role)
- [ ] PayHere supports monthly recurring in Phase 1 (annual manual renewal if not supported by PayHere recurring)
- [ ] Currency: LKR for PayHere; USD for Stripe (pricing page shows both if PayHere is active)

---

### US-009.6 — Admin Subscription Management
**As an** admin,
**I want** to view subscription records and manually manage them,
**So that** I can handle edge cases (refunds, gifts, offline payments) without touching the database directly.

**Acceptance Criteria:**
- [ ] Route: `/admin/subscriptions` — Admin role only
- [ ] Table: User, Plan, Start Date, End Date, Status (Active/Cancelled/PastDue/Expired), Payment Provider
- [ ] Filter by: Status, Plan, Provider, date range
- [ ] Manual grant: Admin can assign Premium to any user (for offline payments, gifts, compensation)
  - Sets `Subscription` record manually; sets user role to `PremiumUser`
- [ ] Manual revoke: Admin can cancel Premium access immediately (for fraud, refunds)
- [ ] View payment history per user (pulled from Stripe API if Stripe subscriber)
- [ ] API: `GET /api/admin/subscriptions`, `POST /api/admin/subscriptions/grant`, `POST /api/admin/subscriptions/revoke`

---

## Dependencies

| Dependency              | Type     | Notes                                                       |
|-------------------------|----------|-------------------------------------------------------------|
| EPIC-001                | Internal | Project scaffold                                            |
| EPIC-002                | Internal | Auth required — subscription tied to authenticated user     |
| EPIC-003                | Internal | Premium content gating implemented in EPIC-003              |
| EPIC-008                | Internal | Admin subscription management panel                         |
| Stripe account          | External | Stripe API keys, webhook configuration                      |
| PayHere account         | External | PayHere merchant account (for Sri Lanka market)             |
| Email service           | External | Payment failure notifications                               |

---

## Definition of Done

- [ ] All user stories acceptance criteria checked
- [ ] End-to-end payment flow tested in Stripe test mode: pricing → checkout → webhook → premium access
- [ ] Premium access: user can access a premium lesson immediately after successful payment
- [ ] Cancellation webhook tested: access revoked at end of billing period (not immediately)
- [ ] Payment failure webhook tested: user receives email; grace period applies
- [ ] Webhook signature verification tested: tampered webhook returns `400`
- [ ] Stripe Customer Portal functional: user can update payment method and cancel
- [ ] Admin manual grant tested: user receives premium access without going through Stripe
- [ ] PayHere flow tested in sandbox environment (if available before launch)
- [ ] No plaintext Stripe keys in codebase — environment variables only

---

## Effort Estimate

| Story    | Complexity |
|----------|------------|
| US-009.1 | M          |
| US-009.2 | M          |
| US-009.3 | L          |
| US-009.4 | S          |
| US-009.5 | L          |
| US-009.6 | M          |

**Total Epic Complexity:** Extra Large
**Suggested Sprint Allocation:** 2–3 sprints (Phase 2)
