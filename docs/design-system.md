# Design System
## Creolive Digital — Learning Hub

**Document Version:** 1.0
**Date:** 2026-03-22
**Prepared by:** Solution Architecture / UI-UX Design (Creolive Digital)
**Status:** Draft

---

## 1. Brand Identity

Creolive Digital's visual identity is built on three core pillars: **creative energy** (lime green), **digital trust** (cobalt blue), and **bold action** (vivid red). The design system translates this identity into a consistent, accessible, and scalable UI language across the Learning Hub.

**Brand Tagline:** *Where Imagination Becomes Real*

---

## 2. Color System

### 2.1 Brand Primary Colors

Extracted directly from the Creolive Digital logo.

| Token                    | Name           | Hex       | RGB               | Usage                                           |
|--------------------------|----------------|-----------|-------------------|-------------------------------------------------|
| `--color-brand-blue`     | Cobalt Blue    | `#1F3FA0` | 31, 63, 160       | Primary actions, nav, headings, links           |
| `--color-brand-red`      | Vivid Red      | `#E31E24` | 227, 30, 36       | Accent, CTAs, badges, "Digital" branding        |
| `--color-brand-lime`     | Lime Green     | `#8DC63F` | 141, 198, 63      | Success, highlights, play/progress indicators   |
| `--color-brand-navy`     | Dark Navy      | `#152E80` | 21, 46, 128       | Hover states, depth, footer background          |
| `--color-brand-white`    | Pure White     | `#FFFFFF` | 255, 255, 255     | Page background, card surfaces                  |

---

### 2.2 Blue Scale (Primary)

Derived from Brand Blue `#1F3FA0` for full tonal range.

| Token                    | Hex       | Usage                                     |
|--------------------------|-----------|-------------------------------------------|
| `--blue-50`              | `#EEF1FB` | Hover backgrounds, tinted panels          |
| `--blue-100`             | `#C9D3F3` | Light badges, disabled state fills        |
| `--blue-200`             | `#A0B2EA` | Skeleton loaders, inactive tab underlines |
| `--blue-300`             | `#6F8ADD` | Secondary link color                      |
| `--blue-400`             | `#4464CE` | Icon fills, chip backgrounds              |
| `--blue-500`             | `#1F3FA0` | **Brand Blue — primary buttons, links**   |
| `--blue-600`             | `#1A3490` | Button hover state                        |
| `--blue-700`             | `#152E80` | **Brand Navy — pressed, footer**          |
| `--blue-800`             | `#0F2060` | Dark section backgrounds                  |
| `--blue-900`             | `#091440` | Deepest navy — hero dark overlays         |

---

### 2.3 Red Scale (Accent / CTA)

Derived from Brand Red `#E31E24`.

| Token                    | Hex       | Usage                                         |
|--------------------------|-----------|-----------------------------------------------|
| `--red-50`               | `#FDE9E9` | Error background panels                       |
| `--red-100`              | `#FAC3C4` | Error input borders (light)                   |
| `--red-200`              | `#F59597` | Soft danger badges                            |
| `--red-300`              | `#EE5C5F` | Warning accent, unread indicators             |
| `--red-400`              | `#E83B3F` | Secondary CTA hover                           |
| `--red-500`              | `#E31E24` | **Brand Red — primary CTA, "Premium" badge**  |
| `--red-600`              | `#C81A1F` | CTA hover / pressed                           |
| `--red-700`              | `#A81519` | Destructive actions (delete buttons)          |
| `--red-800`              | `#880F13` | Error text on light backgrounds               |
| `--red-900`              | `#5C070A` | Critical error headings                       |

---

### 2.4 Lime Scale (Success / Progress)

Derived from Brand Lime `#8DC63F`.

| Token                    | Hex       | Usage                                          |
|--------------------------|-----------|------------------------------------------------|
| `--lime-50`              | `#F4FAE8` | Success background panels                      |
| `--lime-100`             | `#DCEFC5` | Completed lesson row tint                      |
| `--lime-200`             | `#C3E49E` | Progress bar track                             |
| `--lime-300`             | `#A9D875` | Secondary success indicators                   |
| `--lime-400`             | `#9DCE58` | Active state for free content badge            |
| `--lime-500`             | `#8DC63F` | **Brand Lime — progress fill, play icons**     |
| `--lime-600`             | `#76A833` | Hover on lime elements                         |
| `--lime-700`             | `#5E8A28` | Dark success text                              |
| `--lime-800`             | `#456B1C` | Pressed / deep success                         |
| `--lime-900`             | `#2C4810` | Success headings on dark backgrounds           |

---

### 2.5 Neutral Scale (Grey)

Used for text, borders, backgrounds, and surfaces.

| Token                    | Hex       | Usage                                         |
|--------------------------|-----------|-----------------------------------------------|
| `--grey-0`               | `#FFFFFF` | Page background, card surface                 |
| `--grey-50`              | `#F8F9FA` | Section alternating background                |
| `--grey-100`             | `#F1F3F5` | Input background, table row hover             |
| `--grey-200`             | `#E9ECEF` | Dividers, borders                             |
| `--grey-300`             | `#DEE2E6` | Input border default                          |
| `--grey-400`             | `#CED4DA` | Placeholder text, disabled borders            |
| `--grey-500`             | `#ADB5BD` | Disabled text, secondary icons                |
| `--grey-600`             | `#6C757D` | Body text secondary / captions                |
| `--grey-700`             | `#495057` | Body text default                             |
| `--grey-800`             | `#343A40` | Headings, strong text                         |
| `--grey-900`             | `#212529` | Primary text, highest contrast                |

---

### 2.6 Semantic Color Tokens

These map brand/neutral colors to semantic UI meaning. Use these in component styles — never hardcode hex values.

| Token                        | Value              | Usage                                  |
|------------------------------|--------------------|----------------------------------------|
| `--color-primary`            | `--blue-500`       | Primary buttons, links, focus rings    |
| `--color-primary-hover`      | `--blue-600`       | Hover on primary elements              |
| `--color-primary-dark`       | `--blue-700`       | Footer, dark nav                       |
| `--color-accent`             | `--red-500`        | CTAs, premium badge, key highlights    |
| `--color-accent-hover`       | `--red-600`        | Hover on accent buttons                |
| `--color-success`            | `--lime-500`       | Success state, progress fill           |
| `--color-success-bg`         | `--lime-50`        | Success alert backgrounds              |
| `--color-danger`             | `--red-700`        | Delete, destructive actions            |
| `--color-danger-bg`          | `--red-50`         | Error alert backgrounds                |
| `--color-warning`            | `#F59E0B`          | Warning alerts, beta features          |
| `--color-warning-bg`         | `#FFFBEB`          | Warning alert backgrounds              |
| `--color-info`               | `--blue-400`       | Info tooltips, notices                 |
| `--color-info-bg`            | `--blue-50`        | Info alert backgrounds                 |
| `--color-text-primary`       | `--grey-900`       | All primary body text                  |
| `--color-text-secondary`     | `--grey-600`       | Captions, meta, timestamps             |
| `--color-text-disabled`      | `--grey-500`       | Disabled form fields                   |
| `--color-text-inverse`       | `--grey-0`         | Text on dark/colored backgrounds       |
| `--color-text-link`          | `--blue-500`       | Hyperlinks                             |
| `--color-text-link-hover`    | `--blue-700`       | Hyperlink hover                        |
| `--color-bg-page`            | `--grey-0`         | Main page background                   |
| `--color-bg-section`         | `--grey-50`        | Alternating section backgrounds        |
| `--color-bg-card`            | `--grey-0`         | Card / panel backgrounds               |
| `--color-bg-overlay`         | `rgba(21,46,128,0.72)` | Modal overlays, hero overlays      |
| `--color-border-default`     | `--grey-300`       | Default input and card borders         |
| `--color-border-focus`       | `--blue-500`       | Focused input ring                     |
| `--color-border-error`       | `--red-500`        | Error state borders                    |

---

## 3. Typography

### 3.1 Font Families

| Role              | Font                  | Fallback                              |
|-------------------|-----------------------|---------------------------------------|
| Display / Heading | `Inter`               | `Segoe UI`, `Roboto`, sans-serif      |
| Body              | `Inter`               | `Segoe UI`, `Roboto`, sans-serif      |
| Monospace / Code  | `JetBrains Mono`      | `Fira Code`, `Courier New`, monospace |
| Sinhala Script    | `Noto Sans Sinhala`   | system-ui, sans-serif                 |

**Google Fonts import:**
```
Inter: 400, 500, 600, 700, 800
JetBrains Mono: 400, 500
Noto Sans Sinhala: 400, 600, 700
```

---

### 3.2 Type Scale

Uses a **1.25 Major Third** modular scale with a 16px base.

| Token               | Size     | Line Height | Weight | Usage                              |
|---------------------|----------|-------------|--------|------------------------------------|
| `--text-xs`         | `12px`   | 1.5         | 400    | Labels, badges, legal text         |
| `--text-sm`         | `14px`   | 1.5         | 400    | Captions, helper text, meta        |
| `--text-base`       | `16px`   | 1.6         | 400    | Body copy default                  |
| `--text-md`         | `18px`   | 1.5         | 400    | Large body, intro paragraphs       |
| `--text-lg`         | `20px`   | 1.4         | 500    | Card titles, section intros        |
| `--text-xl`         | `24px`   | 1.3         | 600    | H4 headings                        |
| `--text-2xl`        | `28px`   | 1.3         | 600    | H3 headings                        |
| `--text-3xl`        | `34px`   | 1.2         | 700    | H2 headings                        |
| `--text-4xl`        | `42px`   | 1.15        | 700    | H1 page titles                     |
| `--text-5xl`        | `54px`   | 1.1         | 800    | Hero display headings              |
| `--text-display`    | `72px`   | 1.05        | 800    | Landing hero — desktop only        |

---

### 3.3 Heading Styles

| Element | Size Token   | Weight | Color Token              | Margin Bottom |
|---------|--------------|--------|--------------------------|---------------|
| `h1`    | `--text-4xl` | 700    | `--grey-900`             | `24px`        |
| `h2`    | `--text-3xl` | 700    | `--grey-900`             | `20px`        |
| `h3`    | `--text-2xl` | 600    | `--grey-800`             | `16px`        |
| `h4`    | `--text-xl`  | 600    | `--grey-800`             | `12px`        |
| `h5`    | `--text-lg`  | 500    | `--grey-700`             | `8px`         |
| `h6`    | `--text-base`| 500    | `--grey-700`             | `8px`         |

**On dark/blue backgrounds:** headings use `--color-text-inverse` (`#FFFFFF`).
**Brand headings** (hero, feature titles): First word or key term may use `--color-accent` (`#E31E24`) for visual punch.

---

### 3.4 Body Text

| Style          | Size Token    | Weight | Color Token               |
|----------------|---------------|--------|---------------------------|
| Body Default   | `--text-base` | 400    | `--color-text-primary`    |
| Body Large     | `--text-md`   | 400    | `--color-text-primary`    |
| Body Secondary | `--text-sm`   | 400    | `--color-text-secondary`  |
| Caption        | `--text-xs`   | 400    | `--color-text-secondary`  |
| Label          | `--text-sm`   | 500    | `--grey-700`              |
| Code Inline    | `--text-sm`   | 400    | `--red-700`               |
| Code Block     | `--text-sm`   | 400    | `--grey-100` bg, `--grey-900` text |

---

## 4. Spacing System

Uses an **8px base grid**. All spacing tokens are multiples of 4px.

| Token        | Value  | Usage                                     |
|--------------|--------|-------------------------------------------|
| `--space-0`  | `0px`  | Reset                                     |
| `--space-1`  | `4px`  | Micro gaps — icon to label                |
| `--space-2`  | `8px`  | Tight padding — badge inner, chip         |
| `--space-3`  | `12px` | Small padding — button vertical pad       |
| `--space-4`  | `16px` | Default padding — card inner              |
| `--space-5`  | `20px` | Form field spacing                        |
| `--space-6`  | `24px` | Section inner padding                     |
| `--space-8`  | `32px` | Card gap, component margin                |
| `--space-10` | `40px` | Section gap (mobile)                      |
| `--space-12` | `48px` | Section gap (tablet)                      |
| `--space-16` | `64px` | Section gap (desktop)                     |
| `--space-20` | `80px` | Hero section padding                      |
| `--space-24` | `96px` | Large hero / feature sections             |

---

## 5. Border Radius

| Token              | Value   | Usage                                      |
|--------------------|---------|--------------------------------------------|
| `--radius-sm`      | `4px`   | Badges, tags, chips                        |
| `--radius-md`      | `8px`   | Buttons, input fields, small cards         |
| `--radius-lg`      | `12px`  | Cards, panels, dropdowns                   |
| `--radius-xl`      | `16px`  | Large cards, modal dialogs                 |
| `--radius-2xl`     | `24px`  | Feature highlight cards                    |
| `--radius-full`    | `9999px`| Pills, avatar circles, toggle switches     |

---

## 6. Shadows & Elevation

| Token              | Value                                              | Usage                          |
|--------------------|----------------------------------------------------|--------------------------------|
| `--shadow-xs`      | `0 1px 2px rgba(21,46,128,0.06)`                   | Input fields, subtle depth     |
| `--shadow-sm`      | `0 2px 4px rgba(21,46,128,0.08)`                   | Default card shadow            |
| `--shadow-md`      | `0 4px 12px rgba(21,46,128,0.12)`                  | Hover card elevation           |
| `--shadow-lg`      | `0 8px 24px rgba(21,46,128,0.16)`                  | Dropdown, popover              |
| `--shadow-xl`      | `0 16px 40px rgba(21,46,128,0.20)`                 | Modal dialogs                  |
| `--shadow-focus`   | `0 0 0 3px rgba(31,63,160,0.30)`                   | Focus ring — keyboard nav      |
| `--shadow-focus-error` | `0 0 0 3px rgba(227,30,36,0.25)`               | Error focus ring               |

> Shadow color is derived from `--brand-navy` (`#152E80`) for brand coherence, never pure black.

---

## 7. Iconography

- **Library:** Material Icons (filled set — aligns with Angular Material)
- **Supplementary:** Custom SVG icons for brand-specific elements (play button, tools, topics)
- **Sizes:**

| Token         | Size  | Usage                               |
|---------------|-------|-------------------------------------|
| `--icon-xs`   | 14px  | Inline text icons                   |
| `--icon-sm`   | 18px  | Button icons, chip icons            |
| `--icon-md`   | 24px  | Default icon size                   |
| `--icon-lg`   | 32px  | Feature card icons                  |
| `--icon-xl`   | 48px  | Empty states, onboarding            |
| `--icon-2xl`  | 64px  | Hero illustrations                  |

- **Color:** Icons inherit semantic token colors — `--color-primary` for navigation, `--color-accent` for CTAs, `--grey-500` for muted/secondary.
- **Play icon** inside "C" logo shape: always uses `--color-brand-lime` (`#8DC63F`).

---

## 8. Component Design Tokens

### 8.1 Buttons

#### Variants

| Variant        | Background           | Text                   | Border               | Hover Background     |
|----------------|----------------------|------------------------|----------------------|----------------------|
| Primary        | `--color-primary`    | `--grey-0`             | none                 | `--color-primary-hover` |
| Accent (CTA)   | `--color-accent`     | `--grey-0`             | none                 | `--color-accent-hover` |
| Secondary      | `--grey-0`           | `--color-primary`      | `--color-primary`    | `--blue-50`          |
| Ghost          | transparent          | `--color-primary`      | none                 | `--blue-50`          |
| Danger         | `--color-danger`     | `--grey-0`             | none                 | `--red-800`          |
| Lime (Success) | `--color-success`    | `--grey-0`             | none                 | `--lime-600`         |
| Disabled       | `--grey-200`         | `--grey-500`           | none                 | `--grey-200`         |

#### Sizes

| Size   | Height | Padding H  | Font Size Token | Border Radius  |
|--------|--------|------------|-----------------|----------------|
| `sm`   | 32px   | 12px       | `--text-sm`     | `--radius-md`  |
| `md`   | 40px   | 16px       | `--text-base`   | `--radius-md`  |
| `lg`   | 48px   | 24px       | `--text-md`     | `--radius-md`  |
| `xl`   | 56px   | 32px       | `--text-lg`     | `--radius-lg`  |
| `pill` | 40px   | 20px       | `--text-base`   | `--radius-full`|

#### States
- **Hover:** Darken background by one shade step; box-shadow `--shadow-sm`
- **Active/Pressed:** Darken by two shade steps; scale `0.98`
- **Focus:** `--shadow-focus` (3px ring, brand blue)
- **Disabled:** `--grey-200` background, `--grey-500` text; `cursor: not-allowed`
- **Loading:** Spinner icon replaces label; opacity `0.8`

---

### 8.2 Form Inputs

| State    | Border                    | Background    | Label Color        | Shadow               |
|----------|---------------------------|---------------|--------------------|----------------------|
| Default  | `--color-border-default`  | `--grey-0`    | `--grey-700`       | `--shadow-xs`        |
| Focus    | `--color-border-focus`    | `--grey-0`    | `--color-primary`  | `--shadow-focus`     |
| Error    | `--color-border-error`    | `--red-50`    | `--red-700`        | `--shadow-focus-error` |
| Success  | `--lime-500`              | `--lime-50`   | `--lime-700`       | none                 |
| Disabled | `--grey-300`              | `--grey-100`  | `--grey-500`       | none                 |

- **Height:** 40px (md), 48px (lg)
- **Padding:** `--space-3` vertical, `--space-4` horizontal
- **Border radius:** `--radius-md`
- **Helper text:** `--text-sm`, `--color-text-secondary`
- **Error text:** `--text-sm`, `--red-700`

---

### 8.3 Cards

| Card Type          | Usage                                     | Padding     | Border Radius  | Shadow         |
|--------------------|-------------------------------------------|-------------|----------------|----------------|
| Content Card       | Blog posts, lesson tiles                  | `--space-6` | `--radius-lg`  | `--shadow-sm`  |
| Feature Card       | Homepage feature highlights               | `--space-8` | `--radius-xl`  | `--shadow-md`  |
| Tool Card          | Tools listing                             | `--space-6` | `--radius-lg`  | `--shadow-sm`  |
| Topic Card         | Learn section — topic tiles               | `--space-6` | `--radius-lg`  | `--shadow-sm`  |
| Premium Card       | Pricing tiers                             | `--space-8` | `--radius-xl`  | `--shadow-lg`  |
| Admin Data Card    | Admin panel statistics                    | `--space-6` | `--radius-lg`  | `--shadow-sm`  |

**Card hover state:** `transform: translateY(-4px)`, shadow upgrades from `--shadow-sm` to `--shadow-md`, transition `200ms ease`.

**Premium card accent:** Top border `4px solid --color-accent` (`#E31E24`). Badge "PREMIUM" uses `--red-500` background.

**Free content badge:** `--lime-500` background, `--grey-0` text.

---

### 8.4 Badges & Tags

| Type         | Background      | Text Color      | Border Radius    |
|--------------|-----------------|-----------------|------------------|
| Primary      | `--blue-100`    | `--blue-700`    | `--radius-sm`    |
| Accent       | `--red-100`     | `--red-700`     | `--radius-sm`    |
| Success      | `--lime-100`    | `--lime-700`    | `--radius-sm`    |
| Warning      | `#FEF3C7`       | `#92400E`       | `--radius-sm`    |
| Danger       | `--red-50`      | `--red-800`     | `--radius-sm`    |
| Grey         | `--grey-100`    | `--grey-700`    | `--radius-sm`    |
| Pill (tag)   | `--blue-50`     | `--blue-600`    | `--radius-full`  |
| Premium      | `--red-500`     | `--grey-0`      | `--radius-full`  |
| Free         | `--lime-500`    | `--grey-0`      | `--radius-full`  |
| Beginner     | `--lime-100`    | `--lime-700`    | `--radius-full`  |
| Intermediate | `--blue-100`    | `--blue-700`    | `--radius-full`  |
| Advanced     | `--red-100`     | `--red-700`     | `--radius-full`  |
| New          | `--red-500`     | `--grey-0`      | `--radius-full`  |

- **Font:** `--text-xs`, weight 600, uppercase tracking `0.05em`
- **Padding:** 2px 8px

---

### 8.5 Navigation

#### Navbar (Public)
- **Background:** `--grey-0` with `--shadow-sm` on scroll
- **Logo:** Full color brand logo
- **Nav links:** `--text-base`, `--grey-700`; hover `--color-primary`
- **Active link:** `--color-primary`, underline `2px solid --color-primary`
- **CTA Button:** "Get Started" — Accent variant (`--red-500`)
- **Auth links:** Login — Ghost Blue; Register — Primary Blue

#### Navbar Dark Variant (hero sections)
- **Background:** `--blue-900` (`#091440`)
- **Nav links:** `--grey-300`; hover `--grey-0`
- **Logo:** White variant

#### Admin Sidebar
- **Background:** `--blue-900` (`#091440`)
- **Active item:** `--blue-700` background, `--grey-0` text, left border `3px solid --lime-500`
- **Hover item:** `--blue-800` background
- **Icon color:** `--blue-300` default, `--grey-0` active
- **Section labels:** `--text-xs`, uppercase, `--blue-400`

---

### 8.6 Progress Indicators

| Component             | Color                 | Track Color     |
|-----------------------|-----------------------|-----------------|
| Lesson progress bar   | `--lime-500`          | `--grey-200`    |
| Topic completion ring | `--lime-500`          | `--grey-200`    |
| Loading spinner       | `--color-primary`     | transparent     |
| Page loading bar      | `--color-accent`      | transparent     |
| Skeleton loader       | `--grey-200`          | `--grey-100`    |

- Progress bar height: `8px`, border-radius `--radius-full`
- Completion milestone: pulse animation using `--lime-400`

---

### 8.7 Alerts & Notifications

| Type    | Background       | Border-left              | Icon Color    | Title Color    |
|---------|------------------|--------------------------|---------------|----------------|
| Info    | `--blue-50`      | `4px solid --blue-500`   | `--blue-500`  | `--blue-800`   |
| Success | `--lime-50`      | `4px solid --lime-500`   | `--lime-600`  | `--lime-800`   |
| Warning | `#FFFBEB`        | `4px solid #F59E0B`      | `#D97706`     | `#92400E`      |
| Danger  | `--red-50`       | `4px solid --red-500`    | `--red-500`   | `--red-800`    |

- **Border radius:** `--radius-md`
- **Padding:** `--space-4`
- Toast notifications: Fixed bottom-right, `--shadow-lg`, stacked with `--space-2` gap

---

### 8.8 Modal / Dialog

- **Overlay:** `rgba(21,46,128,0.72)` — brand navy semi-transparent
- **Dialog background:** `--grey-0`
- **Border radius:** `--radius-xl`
- **Shadow:** `--shadow-xl`
- **Header:** `--space-6` padding, `h3` size, `--grey-900`
- **Footer:** right-aligned buttons; Cancel (Ghost) + Confirm (Primary or Danger)
- **Max-width:** 480px (sm), 640px (md), 800px (lg)

---

### 8.9 Tables (Admin)

| Element          | Style                                        |
|------------------|----------------------------------------------|
| Header row       | `--blue-900` bg, `--grey-0` text, `--text-sm` uppercase |
| Body row default | `--grey-0` bg                                |
| Body row hover   | `--grey-50` bg                               |
| Body row striped | `--grey-50` odd rows                         |
| Border           | `1px solid --grey-200` between rows          |
| Selected row     | `--blue-50` bg, left border `--color-primary`|
| Action icons     | `--blue-500` (edit), `--red-500` (delete)    |

---

## 9. Layout System

### 9.1 Breakpoints

| Token         | Width     | Device              |
|---------------|-----------|---------------------|
| `xs`          | 0–575px   | Mobile portrait     |
| `sm`          | 576–767px | Mobile landscape    |
| `md`          | 768–991px | Tablet              |
| `lg`          | 992–1199px| Small desktop       |
| `xl`          | 1200–1399px| Desktop            |
| `2xl`         | 1400px+   | Large desktop       |

### 9.2 Container

| Breakpoint | Max-width | Horizontal padding |
|------------|-----------|--------------------|
| `xs / sm`  | 100%      | `--space-4` (16px) |
| `md`       | 768px     | `--space-6` (24px) |
| `lg`       | 992px     | `--space-8` (32px) |
| `xl`       | 1200px    | `--space-8` (32px) |
| `2xl`      | 1320px    | `--space-8` (32px) |

### 9.3 Grid

- **Column system:** 12 columns
- **Gap:** `--space-6` (24px) desktop, `--space-4` (16px) mobile
- **Common layouts:**
  - Topic cards: 3-up (`xl`), 2-up (`md`), 1-up (`sm`)
  - Blog cards: 3-up (`xl`), 2-up (`md`), 1-up (`sm`)
  - Admin grid: Sidebar `240px` fixed + fluid content area
  - Dashboard stats: 4-up (`xl`), 2-up (`md`), 1-up (`sm`)

---

## 10. Motion & Animation

| Token                   | Value       | Usage                                      |
|-------------------------|-------------|--------------------------------------------|
| `--duration-instant`    | `80ms`      | Micro-interactions (toggle, checkbox)      |
| `--duration-fast`       | `150ms`     | Button hover, badge transitions            |
| `--duration-normal`     | `250ms`     | Card hover, dropdown open                  |
| `--duration-slow`       | `400ms`     | Modal/dialog enter/exit                    |
| `--duration-slower`     | `600ms`     | Page transitions, hero reveals             |
| `--ease-default`        | `ease`      | Most transitions                           |
| `--ease-in-out`         | `cubic-bezier(0.4,0,0.2,1)` | Material-style easing       |
| `--ease-spring`         | `cubic-bezier(0.34,1.56,0.64,1)` | Bouncy card hover      |

**Motion principles:**
- All interactive elements have `transition` on hover/focus
- No animation on `prefers-reduced-motion: reduce` — always include this media query
- Progress bars and skeleton loaders use subtle pulse animations
- Card hover uses `translateY(-4px)` + shadow upgrade — not scale

---

## 11. SCSS Variables File

This maps directly to `src/styles/_variables.scss` in the Angular project.

```scss
// ============================================================
// Creolive Digital — Design System SCSS Variables
// src/styles/_variables.scss
// ============================================================

// --- Brand Colors ---
$color-brand-blue:    #1F3FA0;
$color-brand-red:     #E31E24;
$color-brand-lime:    #8DC63F;
$color-brand-navy:    #152E80;
$color-brand-white:   #FFFFFF;

// --- Blue Scale ---
$blue-50:   #EEF1FB;
$blue-100:  #C9D3F3;
$blue-200:  #A0B2EA;
$blue-300:  #6F8ADD;
$blue-400:  #4464CE;
$blue-500:  #1F3FA0;  // Brand Blue
$blue-600:  #1A3490;
$blue-700:  #152E80;  // Brand Navy
$blue-800:  #0F2060;
$blue-900:  #091440;

// --- Red Scale ---
$red-50:    #FDE9E9;
$red-100:   #FAC3C4;
$red-200:   #F59597;
$red-300:   #EE5C5F;
$red-400:   #E83B3F;
$red-500:   #E31E24;  // Brand Red
$red-600:   #C81A1F;
$red-700:   #A81519;
$red-800:   #880F13;
$red-900:   #5C070A;

// --- Lime Scale ---
$lime-50:   #F4FAE8;
$lime-100:  #DCEFC5;
$lime-200:  #C3E49E;
$lime-300:  #A9D875;
$lime-400:  #9DCE58;
$lime-500:  #8DC63F;  // Brand Lime
$lime-600:  #76A833;
$lime-700:  #5E8A28;
$lime-800:  #456B1C;
$lime-900:  #2C4810;

// --- Grey Scale ---
$grey-0:    #FFFFFF;
$grey-50:   #F8F9FA;
$grey-100:  #F1F3F5;
$grey-200:  #E9ECEF;
$grey-300:  #DEE2E6;
$grey-400:  #CED4DA;
$grey-500:  #ADB5BD;
$grey-600:  #6C757D;
$grey-700:  #495057;
$grey-800:  #343A40;
$grey-900:  #212529;

// --- Semantic Tokens ---
$color-primary:           $blue-500;
$color-primary-hover:     $blue-600;
$color-primary-dark:      $blue-700;
$color-accent:            $red-500;
$color-accent-hover:      $red-600;
$color-success:           $lime-500;
$color-success-bg:        $lime-50;
$color-danger:            $red-700;
$color-danger-bg:         $red-50;
$color-warning:           #F59E0B;
$color-warning-bg:        #FFFBEB;
$color-info:              $blue-400;
$color-info-bg:           $blue-50;

$color-text-primary:      $grey-900;
$color-text-secondary:    $grey-600;
$color-text-disabled:     $grey-500;
$color-text-inverse:      $grey-0;
$color-text-link:         $blue-500;
$color-text-link-hover:   $blue-700;

$color-bg-page:           $grey-0;
$color-bg-section:        $grey-50;
$color-bg-card:           $grey-0;
$color-bg-overlay:        rgba($color-brand-navy, 0.72);

$color-border-default:    $grey-300;
$color-border-focus:      $blue-500;
$color-border-error:      $red-500;

// --- Typography ---
$font-sans:     'Inter', 'Segoe UI', Roboto, sans-serif;
$font-mono:     'JetBrains Mono', 'Fira Code', 'Courier New', monospace;
$font-sinhala:  'Noto Sans Sinhala', system-ui, sans-serif;

$text-xs:     0.75rem;    // 12px
$text-sm:     0.875rem;   // 14px
$text-base:   1rem;       // 16px
$text-md:     1.125rem;   // 18px
$text-lg:     1.25rem;    // 20px
$text-xl:     1.5rem;     // 24px
$text-2xl:    1.75rem;    // 28px
$text-3xl:    2.125rem;   // 34px
$text-4xl:    2.625rem;   // 42px
$text-5xl:    3.375rem;   // 54px
$text-display: 4.5rem;    // 72px

// --- Spacing ---
$space-0:   0px;
$space-1:   4px;
$space-2:   8px;
$space-3:   12px;
$space-4:   16px;
$space-5:   20px;
$space-6:   24px;
$space-8:   32px;
$space-10:  40px;
$space-12:  48px;
$space-16:  64px;
$space-20:  80px;
$space-24:  96px;

// --- Border Radius ---
$radius-sm:   4px;
$radius-md:   8px;
$radius-lg:   12px;
$radius-xl:   16px;
$radius-2xl:  24px;
$radius-full: 9999px;

// --- Shadows ---
$shadow-xs:          0 1px 2px rgba($color-brand-navy, 0.06);
$shadow-sm:          0 2px 4px rgba($color-brand-navy, 0.08);
$shadow-md:          0 4px 12px rgba($color-brand-navy, 0.12);
$shadow-lg:          0 8px 24px rgba($color-brand-navy, 0.16);
$shadow-xl:          0 16px 40px rgba($color-brand-navy, 0.20);
$shadow-focus:       0 0 0 3px rgba($color-primary, 0.30);
$shadow-focus-error: 0 0 0 3px rgba($color-accent, 0.25);

// --- Transitions ---
$duration-instant:  80ms;
$duration-fast:     150ms;
$duration-normal:   250ms;
$duration-slow:     400ms;
$duration-slower:   600ms;
$ease-default:      ease;
$ease-material:     cubic-bezier(0.4, 0, 0.2, 1);
$ease-spring:       cubic-bezier(0.34, 1.56, 0.64, 1);

// --- Breakpoints ---
$bp-sm:   576px;
$bp-md:   768px;
$bp-lg:   992px;
$bp-xl:   1200px;
$bp-2xl:  1400px;

// --- Z-Index ---
$z-base:    0;
$z-raised:  10;
$z-dropdown: 100;
$z-sticky:  200;
$z-overlay: 300;
$z-modal:   400;
$z-toast:   500;
```

---

## 12. Angular Material Theme Configuration

Map the design tokens to Angular Material's theming system in `src/styles/styles.scss`.

```scss
@use '@angular/material' as mat;

// Define brand palettes
$creolive-blue-palette: (
  50:   #EEF1FB,
  100:  #C9D3F3,
  200:  #A0B2EA,
  300:  #6F8ADD,
  400:  #4464CE,
  500:  #1F3FA0,  // default
  600:  #1A3490,
  700:  #152E80,
  800:  #0F2060,
  900:  #091440,
  contrast: (
    50:   #212529,
    100:  #212529,
    200:  #212529,
    300:  #FFFFFF,
    400:  #FFFFFF,
    500:  #FFFFFF,
    600:  #FFFFFF,
    700:  #FFFFFF,
    800:  #FFFFFF,
    900:  #FFFFFF,
  )
);

$creolive-red-palette: (
  50:   #FDE9E9,
  100:  #FAC3C4,
  200:  #F59597,
  300:  #EE5C5F,
  400:  #E83B3F,
  500:  #E31E24,  // default
  600:  #C81A1F,
  700:  #A81519,
  800:  #880F13,
  900:  #5C070A,
  contrast: (
    50:   #212529,
    100:  #212529,
    200:  #212529,
    300:  #FFFFFF,
    400:  #FFFFFF,
    500:  #FFFFFF,
    600:  #FFFFFF,
    700:  #FFFFFF,
    800:  #FFFFFF,
    900:  #FFFFFF,
  )
);

$creolive-lime-palette: (
  50:   #F4FAE8,
  100:  #DCEFC5,
  200:  #C3E49E,
  300:  #A9D875,
  400:  #9DCE58,
  500:  #8DC63F,  // default
  600:  #76A833,
  700:  #5E8A28,
  800:  #456B1C,
  900:  #2C4810,
  contrast: (
    50:   #212529,
    100:  #212529,
    200:  #212529,
    300:  #212529,
    400:  #212529,
    500:  #FFFFFF,
    600:  #FFFFFF,
    700:  #FFFFFF,
    800:  #FFFFFF,
    900:  #FFFFFF,
  )
);

$creolive-primary:   mat.define-palette($creolive-blue-palette, 500, 300, 700);
$creolive-accent:    mat.define-palette($creolive-red-palette, 500, 300, 700);
$creolive-warn:      mat.define-palette($creolive-red-palette, 700);

$creolive-theme: mat.define-light-theme((
  color: (
    primary: $creolive-primary,
    accent:  $creolive-accent,
    warn:    $creolive-warn,
  ),
  typography: mat.define-typography-config(
    $font-family: "'Inter', 'Segoe UI', Roboto, sans-serif",
  ),
  density: 0,
));

@include mat.all-component-themes($creolive-theme);
```

---

## 13. Accessibility (A11y)

| Requirement                  | Implementation                                             |
|------------------------------|------------------------------------------------------------|
| Color contrast (WCAG AA)     | All text/background combos meet 4.5:1 minimum ratio        |
| Large text contrast          | 3:1 minimum for text >= 18px bold / 24px regular           |
| Focus indicators             | `--shadow-focus` 3px ring on all interactive elements      |
| Keyboard navigation          | All components navigable via Tab; modals trap focus        |
| Screen reader support        | `aria-label`, `aria-live` regions, role attributes on custom components |
| Color not sole indicator     | Icons + labels always accompany color-only states          |
| Reduced motion               | All animations respect `@media (prefers-reduced-motion: reduce)` |
| Minimum tap target           | 44x44px minimum for all touch targets (mobile)             |
| Form errors                  | Error text `aria-describedby` linked to input              |

**Critical contrast pairs to verify:**

| Text                    | Background         | Ratio Target |
|-------------------------|--------------------|--------------|
| `--grey-0` on `--blue-500` | `#1F3FA0`       | >= 4.5:1     |
| `--grey-0` on `--red-500`  | `#E31E24`       | >= 4.5:1     |
| `--grey-0` on `--lime-500` | `#8DC63F`       | >= 3:1 (large text only — verify) |
| `--grey-900` on `--grey-0` | `#FFFFFF`       | 18:1 (pass)  |
| `--blue-500` on `--grey-0` | `#FFFFFF`       | >= 4.5:1     |

> Note: Lime green `#8DC63F` on white has a contrast ratio of ~2.6:1. **Never use lime for body text on white.** Use it only for graphical elements (progress bars, icons, large decorative text) or pair with a dark background.

---

## 14. Dark Mode (Future Phase)

Token overrides for dark mode via `[data-theme="dark"]` attribute:

```scss
[data-theme="dark"] {
  --color-bg-page:       #0D1117;
  --color-bg-section:    #161B22;
  --color-bg-card:       #1C2333;
  --color-text-primary:  #E6EDF3;
  --color-text-secondary:#8B949E;
  --color-border-default:#30363D;
  --color-primary:       #6F8ADD;   // lighter blue for dark bg
  --color-accent:        #F47474;   // lighter red for dark bg
  --color-success:       #9DCE58;   // lighter lime for dark bg
}
```

---

## 15. Naming Conventions

### CSS Classes
- Component: `cd-{component}` (e.g., `cd-card`, `cd-btn`, `cd-badge`)
- Modifier: `cd-{component}--{variant}` (e.g., `cd-btn--accent`, `cd-card--premium`)
- State: `cd-{component}--{state}` (e.g., `cd-btn--loading`, `cd-input--error`)
- Utility: `cd-{property}-{value}` (e.g., `cd-text-primary`, `cd-bg-section`)

### SCSS Files
- Variables: `_variables.scss`
- Mixins: `_mixins.scss`
- Typography: `_typography.scss`
- Reset: `_reset.scss`
- Utilities: `_utilities.scss`
- Components: `_components.scss`
- Global entry: `styles.scss`

### Angular Component Styles
- Use `::host` to scope component styles
- Use SCSS variables from `_variables.scss` — never hardcode hex
- Prefix custom properties with `--cd-` when exposing component-level tokens

---

## 16. Do / Don't

| Do | Don't |
|----|-------|
| Use semantic color tokens in component SCSS | Hardcode hex values in component files |
| Use `--lime-500` for progress and completion states | Use lime green for body text on white backgrounds |
| Use `--red-500` for CTAs, Premium badges, and emphasis | Overuse red — reserve for action/urgency only |
| Use `--blue-500` as the primary trusted/navigation color | Mix blue and red in the same UI region without clear hierarchy |
| Apply `--shadow-focus` on all keyboard-focusable elements | Remove focus outlines entirely |
| Test contrast on all color pairings | Assume lime on white passes WCAG contrast |
| Use `--grey-900` for primary body text | Use brand colors for long-form reading text |
| Apply transitions with `$duration-normal` and `$ease-material` | Use `transition: all` — always be specific |
| Respect `prefers-reduced-motion` | Play animations for users who have opted out |

---

*This document is the single source of truth for visual design decisions. All UI components in the Angular frontend must reference these tokens. Update version when significant design decisions change.*
