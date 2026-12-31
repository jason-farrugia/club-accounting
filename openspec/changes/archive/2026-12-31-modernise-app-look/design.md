# Design

## Context

`frontend/src/material-theme.scss` calls `mat.theme()` with the azure and blue palettes. `body` uses `--mat-sys-surface` as page background. The screens choose some colours themselves (`surface-container`, `surface-container-lowest`). Angular Material is 22.3.6. A trial Sass compile confirmed that the token and override names used below exist.

## Goals / Non-Goals

**Goals:**
- A screen that uses standard Material components gets the look of `web-look` without styles of its own.
- Use only Angular Material's public theming API and injection tokens.

**Non-Goals:**
- A shared top bar or layout component (#4 builds the layout).
- Changing the type scale, density or any layout.

## Decisions

### 1. Override system tokens, do not generate a palette
`mat.theme()` takes `mat.$blue-palette` (the closest built-in hue to indigo) with `theme-type: light`, and `mat.theme-overrides()` sets the exact values:

| System token | Value |
| --- | --- |
| `primary` / `on-primary` | `#4f46e5` / `#ffffff` |
| `primary-container` / `on-primary-container` | `#e0e7ff` / `#1e1b4b` |
| `background` | `#f3f4f9` |
| `surface`, `surface-container-low`, `surface-container` | `#ffffff` |
| `on-surface` / `on-surface-variant` | `#111827` / `#4b5563` |
| `outline` / `outline-variant` | `#6b7280` / `#e3e5ee` |
| `error` | `#ba1a1a` |

`body` uses `--mat-sys-background`. The tertiary palette is dropped, as nothing asks for one.

*Alternative:* `ng generate @angular/material:theme-color`. It derives tones from a seed, so the light primary would not be exactly `#4f46e5`, and the other values would need overrides anyway.

### 2. Corners and card shadow through component override mixins
`mat.button-overrides` (all button variants, 10px), `mat.form-field-overrides` (outlined, 10px), `mat.card-overrides` (outlined: 16px, elevation `var(--app-card-shadow)`) and `mat.dialog-overrides` (16px), all in the theme file.

*Alternative:* override the system shape tokens. Buttons use `corner-full` and fields `corner-extra-small`, which icon buttons, menus and snackbars also use, so unrelated components would change.

### 3. Outlined cards and fields by default
Material's defaults are a raised card without border and a filled field. `app.config.ts` provides `MAT_CARD_CONFIG` and `MAT_FORM_FIELD_DEFAULT_OPTIONS` so that both default to the outlined appearance, which carries the shared border, corners and shadow. The explicit `appearance` attributes on Login stay.

*Alternative:* require each screen to set `appearance`. A later screen could then miss the look.

### 4. Semibold headings through the headline tokens
`theme-overrides` sets `headline-small` and `headline-medium` (the composite shorthand and the `-weight` token) to weight 600, with unchanged size, line height and family. `index.html` also loads Roboto 600. `styles.css` gives a plain `h1` the `headline-medium` font, so a new screen's page heading is semibold by default. Dialog titles use `headline-small` and become semibold too.

*Alternative:* a global `h1 { font-weight: 600 }`. The components' `font:` shorthand would override it.

### 5. App tokens as CSS variables in the theme file
In the `html` block: `--app-card-shadow`, `--app-menu-background: #151b35`, `--app-menu-text: #c3c8dc`, `--app-menu-active-background: var(--mat-sys-primary)`, `--app-menu-active-text: var(--mat-sys-on-primary)`.

### 6. Top bar border as a global rule
`styles.css` gives `mat-toolbar` a bottom border in `--mat-sys-outline-variant`; its white background comes from `surface`. The dashboard drops its own toolbar background. Its existing rule that keeps the `Sign out` text in the primary colour stays.

## Structure

No new project or folder, and no import changes.

| Place | Change |
| --- | --- |
| `frontend/src/material-theme.scss` | Theme, token and component overrides, app variables, page background |
| `frontend/src/styles.css` | Element rules shared by all screens: `h1`, `mat-toolbar` border |
| `frontend/src/index.html` | Load Roboto 600 |
| `frontend/src/app/app.config.ts` (+ new `app.config.spec.ts`) | Default card and field appearance |
| `frontend/src/app/features/login/login.css`, `features/dashboard/dashboard.css` | Remove own colours; keep layout |

## Risks / Trade-offs

- [jsdom does not compute the theme] → Check computed styles and screenshots in a real browser with a temporary Playwright Chromium outside the repository, stubbing the API on port 5171.
- [Tokens not overridden, such as secondary, keep blue-palette values] → Nothing on the current screens uses them; #4 and #5 can override more if their components show them.
- [The headline composites repeat size, line height and family] → They are in one file beside the theme.
