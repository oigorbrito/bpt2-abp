## 2026-10-04 - Missing ARIA attributes in User Settings Toggles
**Learning:** Found a recurring pattern in the Buyer settings (saved searches) where state-toggling buttons change their visual label but lacked the semantic `aria-pressed` attribute, leaving screen readers without a standard state indicator.
**Action:** Always include `aria-pressed` for toggle buttons in the BPT2 React components, even when the text label changes dynamically.

## 2026-10-19 - Contextual ARIA labels and busy states for list item deletion
**Learning:** Delete buttons on recurring items in list views (e.g. saved searches) often use generic labels like "Remover busca" without specifying which item is targeted, confusing screen reader users. They also lack async busy feedback (`deletingId` tracking), allowing accidental double submits.
**Action:** Always provide descriptive `aria-label`s specifying the target item name/summary and manage explicit `aria-busy` and `disabled` states during asynchronous deletion.
