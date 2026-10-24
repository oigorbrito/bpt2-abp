## 2026-10-04 - Missing ARIA attributes in User Settings Toggles
**Learning:** Found a recurring pattern in the Buyer settings (saved searches) where state-toggling buttons change their visual label but lacked the semantic `aria-pressed` attribute, leaving screen readers without a standard state indicator.
**Action:** Always include `aria-pressed` for toggle buttons in the BPT2 React components, even when the text label changes dynamically.

## 2026-10-05 - Contextual ARIA labels in Repeated Card Actions
**Learning:** Buttons inside list/grid cards (such as saved searches) often repeat generic action labels ("Remover busca", "Desativar monitoramento") without specifying the item. Providing an `aria-label` that starts with the exact visual button text (WCAG 2.5.3) followed by the item title gives screen readers unambiguous context when navigating controls.
**Action:** Append the item descriptor to `aria-label` on repeated card buttons while ensuring the visual text is the prefix of the label.
