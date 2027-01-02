## 2026-10-04 - Missing ARIA attributes in User Settings Toggles
**Learning:** Found a recurring pattern in the Buyer settings (saved searches) where state-toggling buttons change their visual label but lacked the semantic `aria-pressed` attribute, leaving screen readers without a standard state indicator.
**Action:** Always include `aria-pressed` for toggle buttons in the BPT2 React components, even when the text label changes dynamically.

## 2026-10-05 - Contextual ARIA labels and busy states on card list actions
**Learning:** Repeated card actions (e.g. "Remover busca", "Monitorar novas ofertas") across list grids sound identical to screen reader users in button navigation mode. In addition, missing async `deletingId` tracking leaves user interactions unconfirmed during network latency.
**Action:** Always attach specific `aria-label`s referencing the card item title/label to repeated card action buttons, and track per-item loading states with `aria-busy` and explicit loading label feedback.

## 2026-10-05 - Consistent ARIA Busy States on Async Buttons
**Learning:** Screen reader users rely on immediate feedback when an action is processing. While buttons were being disabled during async operations, the lack of `aria-busy` prevented assistive technologies from announcing the processing state explicitly.
**Action:** Always pair `disabled` state with `aria-busy` on buttons triggering async operations (e.g., forms, state transitions) to ensure screen readers announce the loading state correctly.

## 2026-10-16 - Hardcoded aria-selected in Listbox Options
**Learning:** Combobox options in vehicle selection had hardcoded `aria-selected="false"`, preventing screen readers from announcing when an option was actively selected.
**Action:** Dynamically bind `aria-selected={selected?.id === item.id}` on `role="option"` elements when rendering search result listboxes.
