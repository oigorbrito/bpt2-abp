## 2025-05-18 - Explicit ARIA Labels on Dynamic Control Buttons
**Learning:** In interactive combobox and search filter components, dynamic utility buttons like "Limpar veículo" appear conditionally when an item is selected. Adding an explicit `aria-label` ensures screen reader users understand the target context being cleared.
**Action:** Always provide descriptive `aria-label` or `aria-describedby` attributes on contextual action/clear buttons in search and filter controls.
