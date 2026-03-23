# EPIC-011: Bilingual Support — English & Sinhala

**Epic ID:** EPIC-011
**Product:** Creolive Digital — Learning Hub
**Created:** 2026-03-22
**Owner:** Product Owner
**Status:** Planned — Phase 3
**Priority:** P2 — Strategic Market Differentiation

---

## Epic Vision

Creolive Digital's geographic and cultural home base is Sri Lanka. The overwhelming majority of high-quality technical learning content exists only in English — which creates a real barrier for a large segment of the Sri Lankan learner population. By delivering content in both English and Sinhala, Creolive Digital becomes the only platform in the market that speaks to these learners in their own language. That is not a feature. That is a competitive moat. This epic implements the full bilingual infrastructure so content teams can author in either language and users can learn in the language they think in.

---

## Business Value

- Opens the platform to Sinhala-first learners who are currently excluded from English-only content platforms
- Creates a defensible market position — no direct bilingual competitor in the Sri Lankan tech learning space
- Increases total addressable market significantly within Sri Lanka
- Sinhala content builds brand trust and community loyalty among the target demographic
- Bilingual SEO captures both English and Sinhala search queries

---

## Scope

### In Scope
- Angular `ngx-translate` implementation for all UI labels, navigation, and system messages
- Language toggle in the navbar (EN / SI)
- Language preference persistence (localStorage + user profile)
- Sinhala font loading and rendering (Noto Sans Sinhala)
- Content-level language filtering (topics, lessons, blog posts — each has a Language field, already modeled)
- Right-to-left layout: not required (Sinhala is left-to-right)
- Admin UI language: English only (Phase 3)

### Out of Scope
- Machine translation / auto-translation of existing English content
- Sinhala in the admin panel UI (admin team operates in English)
- Tamil language support (future phase)
- English–Sinhala content linking (same topic in two languages linked together — future)

---

## User Stories

### US-011.1 — Language Toggle in Navbar
**As a** user,
**I want** to switch the platform language between English and Sinhala from the navbar,
**So that** I can use the platform in the language I'm most comfortable with.

**Acceptance Criteria:**
- [ ] Language toggle visible in navbar on all public pages: "EN | SI" or flag + language name
- [ ] Toggle is accessible (keyboard operable, `aria-label` set)
- [ ] Switching language updates all UI text instantly without a full page reload
- [ ] Language selection stored in `localStorage` under `creolive_lang`
- [ ] On return visit, stored language preference applied automatically
- [ ] Logged-in users: language preference also saved to user profile (`Language` field on `User` entity)
- [ ] API: `PUT /api/user/profile` accepts `{ preferredLanguage: 'en' | 'si' }`

---

### US-011.2 — UI Translations (ngx-translate)
**As a** Sinhala-speaking user,
**I want** all navigation, buttons, labels, and system messages displayed in Sinhala,
**So that** using the platform feels natural, not like using a foreign product.

**Acceptance Criteria:**
- [ ] `ngx-translate` configured with `en.json` and `si.json` translation files at `src/assets/i18n/`
- [ ] All static UI text uses `translate` pipe or `TranslateService` — no hardcoded English strings in templates
- [ ] Translated strings include: nav labels, button text, form labels, validation messages, empty states, error messages, breadcrumb labels, loading states
- [ ] Missing translation fallback: English (`en.json` as default)
- [ ] Date formatting uses Angular's `DatePipe` with locale set to `si-LK` when Sinhala is active
- [ ] Number formatting respects locale
- [ ] `si.json` is a complete translation file — no keys missing (CI check recommended)

---

### US-011.3 — Sinhala Font Rendering
**As a** Sinhala-speaking user,
**I want** Sinhala text to render correctly and readably,
**So that** I can read content without squinting at malformed characters.

**Acceptance Criteria:**
- [ ] `Noto Sans Sinhala` loaded via Google Fonts in `index.html`
- [ ] When language is `si`, `font-family` on `body` switches to include `Noto Sans Sinhala` as the first font
- [ ] Sinhala text in lessons and blog posts rendered in `Noto Sans Sinhala` (applied via `.lang-si` class on content wrapper)
- [ ] Font weight 400 (body) and 700 (headings) loaded — no synthetic bold
- [ ] Sinhala characters do not overflow containers — `overflow-wrap: break-word` applied
- [ ] Line height for Sinhala body text: 1.8 (Sinhala script is taller and needs more breathing room than Latin)
- [ ] Font subset loaded: only Sinhala Unicode range to minimize page weight

---

### US-011.4 — Content Language Filtering
**As a** Sinhala-speaking learner,
**I want** topics, lessons, and blog posts to be filtered to my chosen language,
**So that** I only see content written in Sinhala when that is my preference.

**Acceptance Criteria:**
- [ ] When language is set to `si`: topics listing shows only `Language = si` topics
- [ ] When language is set to `en`: topics listing shows only `Language = en` topics
- [ ] Blog listing similarly filtered by language preference
- [ ] "Available in Sinhala" indicator on topics list if the user is in English mode but a Sinhala version exists (or vice versa) — future enhancement, not Phase 3 requirement
- [ ] If a user navigates directly to a topic slug that is in a different language than their preference: content displays normally (URL is the source of truth for individual pages)
- [ ] Language filter passed as query parameter to API: `?language=si`
- [ ] API handles missing `language` param: returns all languages (no filtering)

---

### US-011.5 — Admin Content Authoring — Language Assignment
**As an** admin or editor,
**I want** to assign a language to each piece of content I create,
**So that** the filtering system can accurately serve content to the right language audience.

**Acceptance Criteria:**
- [ ] Topic form, Lesson form, and Blog Post form all have a "Language" dropdown: English / Sinhala
- [ ] Language field is required — cannot publish without selecting
- [ ] Default value: English
- [ ] Changing language in the form does not auto-translate content — it is a metadata tag
- [ ] Admin can filter topics/lessons/posts by language in the admin listing tables
- [ ] API enforces `Language` field on all create/update requests

---

## Dependencies

| Dependency              | Type     | Notes                                              |
|-------------------------|----------|----------------------------------------------------|
| EPIC-001                | Internal | SCSS variables include Sinhala font                |
| EPIC-003                | Internal | Topics/lessons already have `Language` field       |
| EPIC-004                | Internal | Blog posts already have `Language` field           |
| EPIC-008                | Internal | Admin content forms need language field            |
| ngx-translate           | Library  | Angular i18n library — add to project in EPIC-001  |
| Translation team        | People   | Sinhala translation of all UI strings — separate workstream |

---

## Definition of Done

- [ ] All user stories acceptance criteria checked
- [ ] Language toggle switches all UI text in under 300ms (no flicker)
- [ ] `si.json` is 100% complete — no missing keys (verified by CI translation check)
- [ ] Sinhala font renders correctly in Chrome, Firefox, Edge on Windows and macOS
- [ ] Topics listing filters correctly when language toggled (Sinhala topics appear; English topics disappear)
- [ ] Language preference persists across page reloads (localStorage)
- [ ] Logged-in user's language preference saved to profile and restored on next login on a different device
- [ ] Line height for Sinhala body text visually checked — no clipping of Sinhala diacritics

---

## Effort Estimate

| Story    | Complexity |
|----------|------------|
| US-011.1 | S          |
| US-011.2 | L          |
| US-011.3 | S          |
| US-011.4 | S          |
| US-011.5 | S          |

**Total Epic Complexity:** Medium
**Suggested Sprint Allocation:** 1–2 sprints (Phase 3)

---

> **Note for Product Owner:** The largest effort in this epic is the human translation work — getting Sinhala translations for all UI strings and any Sinhala-language content. The engineering implementation is straightforward. Plan the translation workstream in parallel with engineering to avoid a delay at the end.
