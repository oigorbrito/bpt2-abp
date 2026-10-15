## 2026-10-04 - Missing ARIA attributes in User Settings Toggles
**Learning:** Found a recurring pattern in the Buyer settings (saved searches) where state-toggling buttons change their visual label but lacked the semantic `aria-pressed` attribute, leaving screen readers without a standard state indicator.
**Action:** Always include `aria-pressed` for toggle buttons in the BPT2 React components, even when the text label changes dynamically.

## 2026-10-15 - Ambiguous Action Buttons in Repeating List Cards
**Learning:** In list views like saved searches, generic action button labels ("Remover busca", "Desativar monitoramento") lack item context for screen reader users navigating sequentially by controls.
**Action:** Append contextual item descriptors to `aria-label` attributes (e.g. `aria-label={\`Remover busca: ${labelText}\`}`) and maintain visual loading feedback (`aria-busy`, "Removendo…").
