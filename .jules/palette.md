## 2026-10-04 - Missing ARIA attributes in User Settings Toggles
**Learning:** Found a recurring pattern in the Buyer settings (saved searches) where state-toggling buttons change their visual label but lacked the semantic `aria-pressed` attribute, leaving screen readers without a standard state indicator.
**Action:** Always include `aria-pressed` for toggle buttons in the BPT2 React components, even when the text label changes dynamically.

## 2026-10-06 - Missing aria-busy on async seller dashboard buttons
**Learning:** While specialized UI components often include `aria-busy` along with the `disabled` state during loading, complex interactive pages like the seller dashboard often miss this crucial accessibility pairing on their primary inline action buttons (e.g., Publish, Pause, Archive). Screen readers rely on `aria-busy` to properly announce loading states when elements change rather than just silently disabling them.
**Action:** Ensure that all buttons throughout the app that disable themselves during an async update also explicitly provide an `aria-busy={state}` attribute.
