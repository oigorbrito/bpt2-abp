## 2026-10-04 - Missing ARIA attributes in User Settings Toggles
**Learning:** Found a recurring pattern in the Buyer settings (saved searches) where state-toggling buttons change their visual label but lacked the semantic `aria-pressed` attribute, leaving screen readers without a standard state indicator.
**Action:** Always include `aria-pressed` for toggle buttons in the BPT2 React components, even when the text label changes dynamically.

## 2026-10-05 - Item-level ARIA Labels and Async Feedback on List Card Actions
**Learning:** In list views with multiple card items (e.g., saved searches), identical button texts like "Remover busca" lack item context for screen readers and can lead to rapid double-clicks if deletion lacks async state feedback.
**Action:** Always pass item-specific labels into `aria-label`s on list card action buttons and set `aria-busy` along with disabled loading states during async item deletion.
