# Tasks

## 1. Theme (`frontend/src`)

- [ ] 1.1 In `material-theme.scss`, switch `mat.theme()` to `mat.$blue-palette` with `theme-type: light`, add the colour overrides of design decision 1 and use `--mat-sys-background` for the page; verify `npm run build` succeeds
- [ ] 1.2 In `material-theme.scss`, define `--app-card-shadow` and the four `--app-menu-*` variables (decision 5) and add the button, form field, card and dialog overrides (decision 2); verify they appear in the built CSS
- [ ] 1.3 Make headings semibold: headline token overrides in `material-theme.scss`, `h1` rule in `styles.css`, Roboto 600 in `index.html` (decision 4); verify `npm run build` succeeds
- [ ] 1.4 Add the `mat-toolbar` bottom border to `styles.css` (decision 6); verify `npm run build` succeeds
- [ ] 1.5 Provide `MAT_CARD_CONFIG` and `MAT_FORM_FIELD_DEFAULT_OPTIONS` with the outlined appearance in `app/app.config.ts`; add `app/app.config.spec.ts` showing that a card and a form field without an `appearance` attribute render outlined, and verify `npm test` passes

## 2. Screens (`frontend/src/app/features`)

- [ ] 2.1 In `login/login.css`, remove the card's own background colour; verify no colour or corner literal remains and the existing login tests pass
- [ ] 2.2 In `dashboard/dashboard.css`, remove the toolbar's own background colour; verify no colour or corner literal remains and the existing dashboard tests pass

## 3. Integration checks

- [ ] 3.1 Run `npm run lint`, `npm test` and `npm run build` in `frontend/`; verify all succeed with no budget warnings and no existing test changed
- [ ] 3.2 In a real browser (temporary Chromium outside the repository, stub API on port 5171), check Login, its required-field and wrong-credentials states and Dashboard at desktop width; verify by computed styles and screenshots the colours (including page, card, texts, resting field and outlined button borders, errors), 10px and 16px corners, card shadow, loaded 600 heading weight, white top bar with bottom border, and unchanged content and layout
- [ ] 3.3 In the same browser with the system preferring dark, verify the screens stay light
- [ ] 3.4 At 360px width, verify that Login (with and without messages) and Dashboard with a long username have no sideways scrolling and that fields, `Sign in` and `Sign out` are usable
- [ ] 3.5 In the same browser, inject a plain `h1` and a `.mat-mdc-dialog-surface` probe, or a temporary uncommitted harness, and verify the semibold heading, the 16px dialog corners and the resolved `--app-menu-*` colours; verify no harness remains in `git status`

## Workflow follow-up

- The docs stage updates `openwiki/web-app.md` with where the look is defined.
