## 2026-10-04 - Missing ARIA attributes in User Settings Toggles
**Learning:** Found a recurring pattern in the Buyer settings (saved searches) where state-toggling buttons change their visual label but lacked the semantic `aria-pressed` attribute, leaving screen readers without a standard state indicator.
**Action:** Always include `aria-pressed` for toggle buttons in the BPT2 React components, even when the text label changes dynamically.

## 2026-10-07 - Missing aria-busy in Seller Dashboard Async Buttons
**Learning:** Found a recurring pattern in the Seller dashboard (`vender` pages) where action buttons triggering async operations visually indicate loading by disabling the button and changing text, but lacked the semantic `aria-busy` attribute, leaving screen readers unaware of the ongoing background request.
**Action:** Always pair the `disabled` attribute with `aria-busy` for buttons triggering async operations in the BPT2 React components.
