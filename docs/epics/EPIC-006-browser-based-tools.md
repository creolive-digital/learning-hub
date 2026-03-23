# EPIC-006: Browser-Based Tools

**Epic ID:** EPIC-006
**Product:** Creolive Digital — Learning Hub
**Created:** 2026-03-22
**Owner:** Product Owner
**Status:** Ready for Sprint Planning
**Priority:** P2 — High Value, Post-Core

---

## Epic Vision

Tools are Creolive Digital's sleeper differentiator. Most learning platforms stop at content. We go further by offering practical, browser-based utilities that learners actually use on the job. A developer replacing text in bulk, a designer resizing images, a burnt-out professional using a mind relaxation tool — these are real daily use cases. Tools require zero login, run entirely in the browser, and bring users back not to learn, but to work. That daily habit is incredibly valuable. And since tools are admin-manageable HTML content, the catalogue can grow indefinitely without code deployments.

---

## Business Value

- Drives repeat visits from users who return for the tools, not just the content
- Zero-friction entry point (no login required) — maximizes exposure to the platform
- Differentiates Creolive Digital from pure content platforms
- Admin-managed HTML tools mean new tools ship without developer involvement
- Tool usage data signals what practical problems users face — informs future course topics

---

## Scope

### In Scope
- Tools listing page
- Individual tool page with safe HTML rendering
- Initial tools: Text Replacer, Image Resizer, Mind Relaxing Tool
- Tool availability to all users (no login required)
- Admin management of tools (stored as HTML content in database — managed via EPIC-008)
- Tool metadata: name, description, icon, tags

### Out of Scope
- Server-side processing (all tools run client-side in browser)
- File upload to server (Image Resizer processes locally in browser)
- Tool usage analytics per user (aggregate counts only in Phase 1)
- Paid/premium tool gating (all tools free in Phase 1)

---

## User Stories

### US-006.1 — Tools Listing Page
**As a** visitor,
**I want** to browse all available browser-based tools,
**So that** I can quickly find and launch the utility I need without navigating through unrelated content.

**Acceptance Criteria:**
- [ ] Page URL: `/tools`
- [ ] Displays all active tools as cards (Tool Card variant from design-system.md)
- [ ] Each card shows: tool icon, tool name, short description, "Open Tool" button (Primary Blue)
- [ ] No login prompt — all tools accessible without authentication
- [ ] Responsive: 3-up (desktop), 2-up (tablet), 1-up (mobile)
- [ ] Empty state if no tools are active
- [ ] Tools ordered by admin-defined display order
- [ ] API: `GET /api/tools` — returns only `IsActive = true` tools

---

### US-006.2 — Individual Tool Page
**As a** user,
**I want** to open a tool and use it directly in my browser without installing anything,
**So that** I can complete my task immediately without friction.

**Acceptance Criteria:**
- [ ] Page URL: `/tools/:tool-slug`
- [ ] Tool name as page `<title>` and `h1`
- [ ] Short description below the title
- [ ] Tool HTML content rendered in a sandboxed `<iframe>` or sanitized container (see US-006.3)
- [ ] Breadcrumb: Home > Tools > [Tool Name]
- [ ] "Back to Tools" link always visible
- [ ] `404` component for unknown tool slugs
- [ ] Page fully responsive — tool container scrollable on mobile if wider than viewport
- [ ] API: `GET /api/tools/:slug` — returns `HtmlContent`, `Name`, `Description`

---

### US-006.3 — Safe HTML Tool Rendering
**As a** security engineer,
**I want** tool HTML to be rendered in a sandboxed environment,
**So that** admin-entered HTML tools cannot compromise the security of the Angular application.

**Acceptance Criteria:**
- [ ] Tool `HtmlContent` is rendered inside a sandboxed `<iframe>` with `sandbox="allow-scripts allow-forms"` attribute
- [ ] `allow-same-origin` is NOT included in the sandbox attribute — prevents cross-origin access
- [ ] Tool `HtmlContent` stored as raw HTML in database but never executed in the Angular component's DOM tree directly
- [ ] Content Security Policy headers permit `iframe` with `self` src
- [ ] Admin-entered HTML passes through a server-side HTML sanitizer before storage to prevent persistent XSS
- [ ] Tools that require `localStorage` access: evaluated per tool (some may need `allow-same-origin` in a documented exception)

---

### US-006.4 — Text Replacer Tool
**As a** developer or content creator,
**I want** a tool that finds and replaces text across a large block of text in my browser,
**So that** I can quickly do bulk text substitutions without a code editor.

**Acceptance Criteria:**
- [ ] Input area: large textarea for the source text
- [ ] "Find" text input field
- [ ] "Replace with" text input field
- [ ] "Case Sensitive" checkbox toggle
- [ ] "Replace All" button — replaces all occurrences instantly
- [ ] "Replace One" button — replaces the next occurrence and highlights it
- [ ] Output displayed in a read-only textarea below (or same area, updated in place)
- [ ] "Copy to Clipboard" button on the output area
- [ ] Match count shown: "Found X occurrences"
- [ ] Entire tool runs client-side — no data sent to server
- [ ] Works with Unicode and Sinhala characters

---

### US-006.5 — Image Resizer Tool
**As a** content creator,
**I want** a tool that resizes images in my browser without uploading them to a server,
**So that** I can quickly resize screenshots or photos while keeping my files private.

**Acceptance Criteria:**
- [ ] Drag-and-drop or file picker for image input (JPEG, PNG, WebP, GIF)
- [ ] Shows original image dimensions and file size after selection
- [ ] Width and Height inputs (numeric, pixels) with "Lock aspect ratio" toggle
- [ ] Changing width auto-calculates height when locked (and vice versa)
- [ ] "Resize" button applies the transformation using `<canvas>` API client-side
- [ ] Preview of resized image shown
- [ ] "Download" button saves the resized image to the user's device
- [ ] File format preserved (or selectable: JPEG / PNG / WebP)
- [ ] Quality slider for JPEG/WebP (50%–100%)
- [ ] Max input image size: 10MB (larger files show a warning, not an error)
- [ ] No image data is ever sent to the server — fully browser-side

---

### US-006.6 — Mind Relaxing Tool
**As a** user feeling overwhelmed or fatigued,
**I want** a simple, calming browser-based experience,
**So that** I can take a short mental break without leaving the platform.

**Acceptance Criteria:**
- [ ] Calming animated visual (CSS animation or canvas — no heavy video files)
- [ ] Ambient sound options (soft rain, white noise, soft music) — user selects or mutes
- [ ] "Breathe with me" guided breathing animation (inhale 4s / hold 4s / exhale 4s cycle)
- [ ] Timer: 1 min / 5 min / 10 min countdown option
- [ ] Visual uses brand lime (`#8DC63F`) and navy (`#152E80`) — calming palette
- [ ] Fullscreen mode supported
- [ ] Sounds optional — tool fully usable without audio
- [ ] Prefers-reduced-motion: breathing animation slows/stops; visual remains

---

### US-006.7 — Tool Homepage Highlight
**As a** product owner,
**I want** tools featured on the homepage,
**So that** first-time visitors immediately discover this differentiating feature.

**Acceptance Criteria:**
- [ ] Homepage includes a "Tools" section with up to 3 featured tool cards
- [ ] Featured tools are the 3 most recently activated tools (no separate "featured" flag in Phase 1)
- [ ] "View All Tools" link leads to `/tools`
- [ ] Tool cards on homepage match the same card design as the tools listing page
- [ ] Section heading: "Practical Tools — No Install Required"

---

## Dependencies

| Dependency              | Type     | Notes                                            |
|-------------------------|----------|--------------------------------------------------|
| EPIC-001                | Internal | Scaffold, design tokens, shared components       |
| EPIC-008                | Internal | Admin must be able to create/activate tools      |
| No auth dependency      | —        | Tools are fully public — EPIC-002 not required   |

---

## Definition of Done

- [ ] All user stories acceptance criteria checked
- [ ] All 3 initial tools (Text Replacer, Image Resizer, Mind Relaxing Tool) fully functional
- [ ] Tool rendering sandbox tested: injected `<script>` in tool HTML cannot access Angular app's `window` or `document`
- [ ] Image Resizer tested: no image data transmitted to server (confirmed in browser network tab)
- [ ] Text Replacer tested with Unicode / Sinhala text
- [ ] Mind Relaxing Tool tested with audio muted and `prefers-reduced-motion` active
- [ ] All tool pages responsive on mobile (375px)
- [ ] `404` handling tested for unknown tool slug
- [ ] Tools listing page accessible without login — confirmed no auth redirect
- [ ] Homepage tool highlight section renders correctly

---

## Effort Estimate

| Story    | Complexity |
|----------|------------|
| US-006.1 | S          |
| US-006.2 | S          |
| US-006.3 | M          |
| US-006.4 | M          |
| US-006.5 | L          |
| US-006.6 | M          |
| US-006.7 | S          |

**Total Epic Complexity:** Large
**Suggested Sprint Allocation:** 2 sprints
